namespace Aigamo.Results;

// Map and FlatMap for a result that holds a tuple, such as the one Combine builds,
// with each element passed as its own argument:
//   .Combine(_ => price).Map((name, price) => new Product(name, price))
// instead of .Map(x => new Product(x.Item1, x.Item2)). C# cannot deconstruct a lambda
// parameter, so these overloads do it. Arities 2..8, as for Combine.
public static partial class ResultExtensions
{
	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, TError, U>(
		this Result<(T0, T1), TError> source,
		Func<T0, T1, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, TError, U>(
		this Result<(T0, T1), TError> source,
		Func<T0, T1, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2), onError: Result.Error<U, TError>);

	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, T2, TError, U>(
		this Result<(T0, T1, T2), TError> source,
		Func<T0, T1, T2, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2, value.Item3)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, T2, TError, U>(
		this Result<(T0, T1, T2), TError> source,
		Func<T0, T1, T2, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2, value.Item3), onError: Result.Error<U, TError>);

	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, T2, T3, TError, U>(
		this Result<(T0, T1, T2, T3), TError> source,
		Func<T0, T1, T2, T3, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2, value.Item3, value.Item4)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, T2, T3, TError, U>(
		this Result<(T0, T1, T2, T3), TError> source,
		Func<T0, T1, T2, T3, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2, value.Item3, value.Item4), onError: Result.Error<U, TError>);

	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, T2, T3, T4, TError, U>(
		this Result<(T0, T1, T2, T3, T4), TError> source,
		Func<T0, T1, T2, T3, T4, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, T2, T3, T4, TError, U>(
		this Result<(T0, T1, T2, T3, T4), TError> source,
		Func<T0, T1, T2, T3, T4, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5), onError: Result.Error<U, TError>);

	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, T2, T3, T4, T5, TError, U>(
		this Result<(T0, T1, T2, T3, T4, T5), TError> source,
		Func<T0, T1, T2, T3, T4, T5, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, value.Item6)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, T2, T3, T4, T5, TError, U>(
		this Result<(T0, T1, T2, T3, T4, T5), TError> source,
		Func<T0, T1, T2, T3, T4, T5, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, value.Item6), onError: Result.Error<U, TError>);

	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, T2, T3, T4, T5, T6, TError, U>(
		this Result<(T0, T1, T2, T3, T4, T5, T6), TError> source,
		Func<T0, T1, T2, T3, T4, T5, T6, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, value.Item6, value.Item7)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, T2, T3, T4, T5, T6, TError, U>(
		this Result<(T0, T1, T2, T3, T4, T5, T6), TError> source,
		Func<T0, T1, T2, T3, T4, T5, T6, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, value.Item6, value.Item7), onError: Result.Error<U, TError>);

	[GenerateAsyncOverloads]
	public static Result<U, TError> Map<T0, T1, T2, T3, T4, T5, T6, T7, TError, U>(
		this Result<(T0, T1, T2, T3, T4, T5, T6, T7), TError> source,
		Func<T0, T1, T2, T3, T4, T5, T6, T7, U> mapping
	) =>
		source.Fold(
			onOk: value => Result.Ok<U, TError>(mapping(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, value.Item6, value.Item7, value.Item8)),
			onError: Result.Error<U, TError>
		);

	[GenerateAsyncOverloads]
	public static Result<U, TError> FlatMap<T0, T1, T2, T3, T4, T5, T6, T7, TError, U>(
		this Result<(T0, T1, T2, T3, T4, T5, T6, T7), TError> source,
		Func<T0, T1, T2, T3, T4, T5, T6, T7, Result<U, TError>> binder
	) => source.Fold(onOk: value => binder(value.Item1, value.Item2, value.Item3, value.Item4, value.Item5, value.Item6, value.Item7, value.Item8), onError: Result.Error<U, TError>);
}
