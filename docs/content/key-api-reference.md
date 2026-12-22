# Key API Reference

A compact list of the core types and fluent members you’ll use most. This is not a full API surface — just the names and signatures you need to get productive.

## Attribute

- `GenerateImposterAttribute`
  - Usage: `[assembly: Imposter.Abstractions.GenerateImposter(typeof(TTarget), bool putInTheSameNamespace = true)]`
  - Parameters:
    - `Type type` — target interface or class
    - `bool putInTheSameNamespace = true` - try to place the generated imposter in the target's namespace

!!! tip "Pro tip"
    Add the attribute at the assembly level in a single file to keep generation centralized and easy to audit.

## Argument Matchers

- `Arg`
  - `static AnyArgMarker Any` — untyped wildcard; implicitly converts to `Arg<T>.Any()` for each parameter type

- `Arg<T>`
  - `static Arg<T> Is(Func<T, bool> predicate)`
  - `static Arg<T> Is(T? value)`
  - `static Arg<T> Is(T? value, IEqualityComparer<T> comparer)`
  - `static Arg<T> IsNot(Func<T, bool> predicate)`
  - `static Arg<T> IsNot(T? value)`
  - `static Arg<T> IsNot(T? value, IEqualityComparer<T> comparer)`
  - `static Arg<T> IsIn(IEnumerable<T> values)`
  - `static Arg<T> IsIn(IEnumerable<T> values, IEqualityComparer<T> comparer)`
  - `static Arg<T> IsNotIn(IEnumerable<T> values)`
  - `static Arg<T> IsNotIn(IEnumerable<T> values, IEqualityComparer<T> comparer)`
  - `static Arg<T> IsDefault()`
  - `static Arg<T> Any()`
  - `Arg<T> Describe(string description)` — a matcher that matches the same values and shows this text in failure messages
  - `static implicit operator Arg<T>(T value)`
  - `static implicit operator Arg<T>(AnyArgMarker _)` — enables `Arg.Any` shorthand

- `OutArg<T>`
  - `static OutArg<T> Any()` — wildcard for `out` parameters

- `SpanArg<T>` — matches the elements of a `Span<T>` parameter
  - `static SpanArg<T> Any()`
  - `static SpanArg<T> Is(params T[] expected)`
  - `static SpanArg<T> Is(T[] expected, IEqualityComparer<T> comparer)`
  - `static SpanArg<T> Is(Func<T[], bool> predicate)`
  - `SpanArg<T> Describe(string description)`
  - `static implicit operator SpanArg<T>(AnyArgMarker _)` — enables `Arg.Any` shorthand

- `ReadOnlySpanArg<T>` — matches the elements of a `ReadOnlySpan<T>` parameter, with the same members as `SpanArg<T>`

- `OutSpanArg<T>` / `OutReadOnlySpanArg<T>`
  - `static Any()` — wildcard for `out Span<T>` / `out ReadOnlySpan<T>` parameters

## Verification Counts

- `Count`
  - `static Count Exactly(int count)`
  - `static Count AtLeast(int count)`
  - `static Count AtMost(int count)`
  - `static Count Never()`
  - `static Count Once()`
  - `static readonly Count Any`

- `VerificationFailedException` — `Expected` describes the expectation; `PerformedInvocations` lists what was found instead
- `MissingImposterException` — `MethodName` is the method's signature, or the qualified name of a property or indexer accessor, such as `Sample.IUser.Age (getter)`; `ConfiguredSetups` lists its setups

See [Failure messages](failure-messages.md).

## Imposter Mode

- `ImposterMode`
  - `Implicit` — missing setups return defaults (loose)
  - `Explicit` — missing setups throw `MissingImposterException` (strict)

## Imposter Instance

- `IHaveImposterInstance<TInstance>`
  - Every generated imposter implements it; `Instance` is the target-typed object to hand to the code under test
  - Use it as a generic constraint when a test helper takes any imposter of a target: `where TImposter : IHaveImposterInstance<TTarget>`
- `ImposterExtensions`
  - `Instance<TInstance>(this IHaveImposterInstance<TInstance> imposter)` — the usual call site: `imposter.Instance()`

## Imposter-wide Verification and Lifecycle

- `IImposter` — every generated imposter implements it, and `ImposterExtensions` offers its members on the imposter itself, as in `imposter.VerifyNoOtherCalls()`. When the target has a member of the same name, cast the imposter: `((IImposter)imposter).Reset()`.
  - `IReadOnlyList<IImposterInvocation> Invocations()` — recorded interactions except property reads, in entry order
  - `void VerifyNoOtherCalls()` — every interaction was covered by a passing check
  - `void VerifyNoInteractions()` — nothing was recorded
  - `void VerifyAllSetupsUsed()` — every setup that isn't `Lenient()` was used
  - `void ClearInvocations()` — clears the recorded interactions and keeps the setups
  - `void Reset()` — clears the setups and stored values too
- `Imposters`
  - `static InvocationOrder InOrder()` — starts an ordered verification
  - `static void VerifyNoOtherCalls(params IImposter[] imposters)`, and the same for `VerifyNoInteractions` and `VerifyAllSetupsUsed`
- `InvocationOrder`
  - `InvocationOrder Then(IInvocationStep step)` — adds the next expected interaction
  - `void Verify()`
- `IInvocationStep` — what `Then(...)` takes: a method, property setter, indexer getter or indexer setter builder, or an event's `Subscribed(matcher)` or `Unsubscribed(matcher)`. Property getters aren't steps.
- `IImposterInvocation` — one recorded interaction: `Member`, `Sequence` and `Exception`. The generated records add the captured values (see [Record types](invocation-history.md#record-types)).
  - `EventSubscriptionInvocation<THandler>` adds `Handler` and `IsSubscription`

See [Verification completeness](verification-completeness.md), [Ordered verification](ordered-verification.md), [Invocation history](invocation-history.md) and [Clear and reset](clear-and-reset.md).

!!! note
    `Imposter.Abstractions` has more public types, such as `TypeCaster` and `SetupCollection<T>`, but only because generated imposters use them. They are hidden from IntelliSense, so don't use them in tests.

## Method Setups (generated)

- Typical fluent members on a method setup builder:
  - `Returns(TResult value)` — for a method returning `Span<T>` or `ReadOnlySpan<T>`, `Returns(T[] value)`: each call returns a span over the array
  - `Returns(Func<TResult> factory)`
  - `Returns(Func<...parameters..., TResult> factory)` — delegate receives in/ref/out/in params
  - `ReturnsAsync(TResult value)`
  - `ReturnsAsync(Func<Task<TResult>> factory)`
  - `Throws(Exception ex)`
  - `Throws<TException>()`
  - `Callback(Action action)` / `Callback(Action<...parameters...> action)`
  - `Then()` — chain next behavior (return/throw/etc.) for subsequent matching calls
  - `Called(Count count)` / `Called(Count count, string? because)` — verify invocation frequency with an optional reason
  - `CallCount()` — the number of matching calls
  - `Invocations` — the matching calls as typed records, in entry order
  - `Lenient()` — after an outcome or callback, excludes the setup from `VerifyAllSetupsUsed()`
- A method whose type parameter allows ref structs: the setup takes matchers for the other parameters only, as in `imposter.Measure<Gauge>(Arg<int>.Any())`, and applies to calls with the same type arguments only (see [Type parameters that allow ref structs](generics.md#type-parameters-that-allow-ref-structs))

## Property Setups (generated)

- Getter: `imposter.Property.Getter()` → supports `Returns(...)`, `Throws(...)`, `Callback(...)`, `Then()`, `Lenient()`, `Called(Count)` / `Called(Count, string? because)`. Reads are only counted, so there's no `Invocations`.
- Setter: `imposter.Property.Setter(Arg<T> valueMatcher)` → supports `Callback(...)`, `Then()`, `Lenient()`, `Called(Count)` / `Called(Count, string? because)`, `Invocations`
- A property of another `ref struct` type: the getter's `Returns` takes only a delegate, and `Setter()` takes no matcher (see [Ref struct properties](properties/index.md#ref-struct-properties))
- Base implementation: `UseBaseImplementation()` (when applicable for classes)

!!! tip "Pro tip"
    Do not edit generated `.g.cs` files. Change behavior via setups or generator inputs, then rebuild.

## Indexer Setups (generated)

- Indexer access: `imposter[Arg<T1>..., Arg<TN>...]`
  - Getter: `.Getter()` → `Returns(...)`, `Throws(...)`, `Callback(...)`, `Then()`, `Lenient()`, `Called(Count)` / `Called(Count, string? because)`, `Invocations`
  - Setter: `.Setter()` → `Callback(...)`, `Then()`, `Lenient()`, `Called(Count)` / `Called(Count, string? because)`, `Invocations`. It matches the keys only, not the value.
  - Base implementation: `UseBaseImplementation()`
  - An indexer of another `ref struct` type: the getter's `Returns` takes only the delegate that gets the keys (see [Ref struct values](indexers/index.md#ref-struct-values))
  - A key of another `ref struct` type takes no `Arg<T>`; an indexer with no other keys, or whose other keys are another indexer's, is set up by a method such as `imposter.Indexer()` (see [Ref struct keys](indexers/index.md#ref-struct-keys))

## Event Helpers (generated)

- Raise: `imposter.Event.Raise(object? sender, EventArgs args)` (or concrete event args type)
- Verify:
  - `imposter.Event.Subscribed(Arg<Delegate>.Is(handler), Count count)` / `Subscribed(..., Count count, string? because)`
  - `imposter.Event.Unsubscribed(Arg<Delegate>.Is(handler), Count count)` / `Unsubscribed(..., Count count, string? because)`
  - `imposter.Event.HandlerInvoked(Arg<Delegate>.Is(handler), Count count)` / `HandlerInvoked(..., Count count, string? because)`
  - `imposter.Event.Raised(senderMatcher, argsMatcher, Count count)` / `Raised(..., Count count, string? because)`
- Order: `Subscribed(handlerMatcher)` and `Unsubscribed(handlerMatcher)`, without a count, return an `IInvocationStep` for `Imposters.InOrder()`
- History: `Subscriptions` and `Unsubscriptions` return `EventSubscriptionInvocation<THandler>` records
- `Lenient()` excludes the event's setups from `VerifyAllSetupsUsed()`

See also: [Cheat Sheet](cheat-sheet.md) and [Limitations](limitations.md).
