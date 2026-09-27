# JIT: closures/delegates passed to an inlineable higher-order method are not eliminated, unlike the equivalent `switch`

> Draft for filing at [dotnet/runtime](https://github.com/dotnet/runtime/issues). Kept in-repo as the write-up of an allocation trade-off this library is weighing: delegate-based `Fold`/`Match` cores vs. an equivalent `switch`.

## Description

When the branches of a small two-case combinator (`Result<T>.Fold(onOk, onError)`) are supplied as **delegates**, each call allocates a closure/delegate that the JIT does not eliminate — even though a **semantically identical** implementation that inlines the branches into a `switch` allocates ~nothing, because escape analysis stack-allocates the intermediate objects.

In other words: the cost is not the `Result` objects (escape analysis already handles those), it's the per-call **closures created at the call site and passed through the combinator**. Because they flow across a delegate boundary, they escape and are heap-allocated. `[MethodImpl(MethodImplOptions.AggressiveInlining)]` on the combinator does not change this.

This is the optimization gap that prevents zero-cost functional abstractions in C# (cf. F#'s `inline`, which inlines a function _and its function-valued arguments_ at compile time and makes `Result.map` allocation-free).

## Minimal repro

Self-contained; no external types. `Fold` is a `switch` in **both** variants, so the only difference is how the per-operation branches are supplied (delegates vs. inlined).

`ea-repro.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <LangVersion>preview</LangVersion>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="BenchmarkDotNet" Version="0.15.8" />
  </ItemGroup>
</Project>
```

`Program.cs`:

```csharp
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;

BenchmarkRunner.Run<Bench>();

public abstract record Result<T>
{
    public sealed record Ok(T value) : Result<T> { public readonly T Value = value; }
    public sealed record Err(string error) : Result<T> { public readonly string Error = error; }

    public static Result<T> OfOk(T value) => new Ok(value);
    public static Result<T> OfErr(string error) => new Err(error);
}

public static class Ext
{
    // Two-branch primitive: a switch in BOTH map variants below.
    public static R Fold<T, R>(this Result<T> s, Func<T, R> onOk, Func<string, R> onErr) => s switch
    {
        Result<T>.Ok ok => onOk(ok.Value),
        Result<T>.Err e => onErr(e.Error),
        _ => throw new InvalidOperationException(),
    };

    // Functional: `v => OfOk(f(v))` captures `f` (a closure) and is passed to Fold.
    public static Result<R> MapViaFold<T, R>(this Result<T> s, Func<T, R> f)
        => s.Fold(onOk: v => Result<R>.OfOk(f(v)), onErr: Result<R>.OfErr);

    // Same semantics, branches inlined into the switch: no per-call closures/delegates.
    public static Result<R> MapViaSwitch<T, R>(this Result<T> s, Func<T, R> f) => s switch
    {
        Result<T>.Ok ok => Result<R>.OfOk(f(ok.Value)),
        Result<T>.Err e => Result<R>.OfErr(e.Error),
        _ => throw new InvalidOperationException(),
    };
}

[MemoryDiagnoser]
public class Bench
{
    // The map selectors capture nothing (cached static delegates), so measured allocation
    // is the combinator machinery + Result objects, not these lambdas.
    [Benchmark(Baseline = true)]
    public Result<int> ViaFold()
        => Result<int>.OfOk(1).MapViaFold(x => x + 1).MapViaFold(x => x * 2).MapViaFold(x => x - 3);

    [Benchmark]
    public Result<int> ViaSwitch()
        => Result<int>.OfOk(1).MapViaSwitch(x => x + 1).MapViaSwitch(x => x * 2).MapViaSwitch(x => x - 3);
}
```

## Results

`net11.0` / RyuJIT / x64, Release:

| Method      |  Mean | Allocated | Alloc ratio |
| ----------- | ----: | --------: | ----------: |
| `ViaFold`   | 26 ns |  **96 B** |        1.00 |
| `ViaSwitch` | 13 ns |  **24 B** |        0.25 |

- `ViaSwitch` = **24 B** = the single returned `Result`. The three intermediate `Ok`s are stack-allocated by escape analysis.
- `ViaFold` = **96 B** = 24 B (same final `Result`; intermediates likewise stack-allocated) **+ 72 B = three closures** (`v => OfOk(f(v))`, one per `MapViaFold`) that escape into `Fold` and are heap-allocated.

So escape analysis is _already_ eliminating the data objects; the residual allocation is entirely the closures that cross the delegate boundary.

## Analysis

For the delegate to be eliminated, the JIT would need — after inlining `MapViaFold` and `Fold` — to:

1. observe that the closure is created at the (now-inlined) call site and does not escape;
2. devirtualize the `Func<>` `Invoke` to the exact lambda target; and
3. scalar-replace / stack-allocate the closure object.

Today this chain doesn't fire for a capturing closure passed as a delegate through inlined generic methods. Indirect delegate invocation is treated conservatively (delegates have reference identity and can escape via storage/comparison), so the closure is kept on the heap.

## What would help

Would it be feasible for escape analysis + guarded/exact devirtualization to eliminate a closure when, after inlining, (a) the delegate is created from a lambda at the call site, (b) it is only ever `Invoke`d (never stored, compared, or otherwise escaping), and (c) its target is statically known? That single capability turns delegate-based higher-order combinators from "allocates per call" into "allocation-free", which is the difference between a usable and an unusable functional abstraction layer on hot paths.

## Notes

- `[MethodImpl(MethodImplOptions.AggressiveInlining)]` on `Fold`/`MapViaFold` does **not** change the numbers — inlining the bodies does not remove the closures. (Measured: still 96 B.)
- F# already provides this at the language level via `inline`, which inlines the function and its function-valued arguments at compile time; the equivalent `Result.map` pipeline is allocation-free. C# has no compile-time higher-order inlining, so it depends entirely on the JIT here.
- Repro run with BenchmarkDotNet's in-process toolchain because 0.15.8's CsProj toolchain does not yet recognize the `net11.0` preview runtime moniker; unrelated to the allocation behavior.

## Prior art & related language proposals

The language-level answer (F#/Kotlin `inline`, which expands the function *and its lambda arguments* at compile time) has been proposed for C# several times but is not championed / on the roadmap. The recurring blocker is the same one that pushes this toward the JIT: reference assemblies carry no method bodies, so cross-assembly compile-time inlining is impossible, and the community consensus leans toward IL rewriting or JIT-time inlining instead.

- [dotnet/csharplang #747 — enforced inlining of functions, including lambdas passed into them](https://github.com/dotnet/csharplang/discussions/747) (closest to F#/Kotlin `inline`; discussion only, 2017–2018)
- [dotnet/csharplang #1413 — Compile-Time method inlining](https://github.com/dotnet/csharplang/discussions/1413)
- [dotnet/csharplang #10010 — Compile-Time Inline Macros](https://github.com/dotnet/csharplang/discussions/10010)
- [dotnet/csharplang #1060 — Struct Lambdas](https://github.com/dotnet/csharplang/issues/1060) (delegate-free lambdas via structs; cf. the JIT-monomorphized `where T : struct, I...` pattern used in the BCL)
- [dotnet/csharplang #3480 — Unified Runtime and Compile-Time Metaprogramming](https://github.com/dotnet/csharplang/discussions/3480)

## Configuration

- .NET SDK 11.0.100-preview.7.26381.103, **Release** build
- RyuJIT, x64
- Windows 11, x64
- BenchmarkDotNet 0.15.8
