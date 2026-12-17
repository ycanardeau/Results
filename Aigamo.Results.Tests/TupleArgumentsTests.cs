namespace Aigamo.Results.Tests;

// Map and FlatMap on a tuple result take each element as its own argument.
public class TupleArgumentsTests
{
	private static readonly Result<(int, string), string> Ok = Result.Ok<(int, string), string>((3, "a"));
	private static readonly Result<(int, string), string> Err = Result.Error<(int, string), string>("boom");

	private static readonly Result<string, string> MappedOk = Result.Ok<string, string>("3a");
	private static readonly Result<string, string> MappedErr = Result.Error<string, string>("boom");

	private static string Sync(int number, string text) => $"{number}{text}";

	private static async Task<string> AsyncFn(int number, string text)
	{
		await Task.Yield();
		return $"{number}{text}";
	}

	private static Result<string, string> Bind(int number, string text) => Result.Ok<string, string>($"{number}{text}");

	private static async Task<Result<string, string>> AsyncBind(int number, string text)
	{
		await Task.Yield();
		return Result.Ok<string, string>($"{number}{text}");
	}

	[Fact]
	public void Map_Ok() => Assert.Equal(MappedOk, Ok.Map((number, text) => $"{number}{text}"));

	[Fact]
	public void Map_Error() => Assert.Equal(MappedErr, Err.Map(Sync));

	[Fact]
	public async Task Map_TaskSource_SyncSelector() =>
		Assert.Equal(MappedOk, await Task.FromResult(Ok).Map(Sync));

	[Fact]
	public async Task Map_SyncSource_AsyncSelector_Ok() =>
		Assert.Equal(MappedOk, await Ok.Map(async (number, text) =>
		{
			await Task.Yield();
			return $"{number}{text}";
		}));

	[Fact]
	public async Task Map_SyncSource_AsyncSelector_Error_preserves_error() =>
		Assert.Equal(MappedErr, await Err.Map(AsyncFn));

	[Fact]
	public async Task Map_TaskSource_AsyncSelector() =>
		Assert.Equal(MappedOk, await Task.FromResult(Ok).Map(AsyncFn));

	[Fact]
	public void FlatMap_Ok() => Assert.Equal(MappedOk, Ok.FlatMap(Bind));

	[Fact]
	public void FlatMap_Error() => Assert.Equal(MappedErr, Err.FlatMap(Bind));

	[Fact]
	public void FlatMap_binder_error() =>
		Assert.Equal(
			Result.Error<string, string>("bind"),
			Ok.FlatMap((_, _) => Result.Error<string, string>("bind"))
		);

	[Fact]
	public async Task FlatMap_SyncSource_AsyncBinder() => Assert.Equal(MappedOk, await Ok.FlatMap(AsyncBind));

	[Fact]
	public async Task FlatMap_TaskSource_AsyncBinder() =>
		Assert.Equal(MappedOk, await Task.FromResult(Ok).FlatMap(AsyncBind));

	// The pair Combine builds goes straight into Map, each element by name.
	[Fact]
	public void After_Combine() =>
		Assert.Equal(
			MappedOk,
			Result.Ok<int, string>(3).Combine(_ => Result.Ok<string, string>("a")).Map((number, text) => $"{number}{text}")
		);

	// A one-parameter lambda still gets the whole tuple.
	[Fact]
	public void One_parameter_lambda_gets_the_tuple() =>
		Assert.Equal(MappedOk, Ok.Map(pair => $"{pair.Item1}{pair.Item2}"));

	[Fact]
	public void Eight_elements() =>
		Assert.Equal(
			Result.Ok<int, string>(36),
			Result
				.Ok<(int, int, int, int, int, int, int, int), string>((1, 2, 3, 4, 5, 6, 7, 8))
				.Map((a, b, c, d, e, f, g, h) => a + b + c + d + e + f + g + h)
		);
}
