# Release notes

## Unreleased: invocation history and verification

New APIs:

- [Invocation history](invocation-history.md): `Invocations` on methods, property setters and indexers, `Subscriptions` and `Unsubscriptions` on events, and `imposter.Invocations()` for all of them.
- [Verification completeness](verification-completeness.md): `VerifyNoOtherCalls()`, `VerifyNoInteractions()`, `VerifyAllSetupsUsed()` and `Lenient()`.
- [Ordered verification](ordered-verification.md): `Imposters.InOrder()`.
- [Clear and reset](clear-and-reset.md): `ClearInvocations()` and `Reset()`.
- [Failure messages](failure-messages.md): `Describe(...)` on matchers, `Called(count, because)`, `VerificationFailedException.Expected` and `MissingImposterException.ConfiguredSetups`.

The following existing behaviors also change:

- Generic verification now uses the caller's type arguments. If an `object` setup supplies the outcome for a `string` call through a compatible adapter, inspect and verify the `string` invocation. The compatible setup still counts as used.
- In Explicit mode, methods, property getters and setters, and indexer setters now record a call that throws `MissingImposterException`, as indexer getters already did. Count verification and completeness checks therefore see that attempt.
- Property setter history is published after its callbacks finish. Verification inside a setter callback does not yet see that assignment. Throwing method calls likewise become visible after callback `finally` blocks complete, preserving final `out` values.
- Successful count checks mark matching interactions covered. Matchers must be deterministic because a successful check may evaluate each recorded input twice. Failed checks leave coverage unchanged.
- Failure text now includes member names, matcher descriptions and, where available, other calls or configured outcomes. Existing assertions against exact message text may need updating; legacy exception constructors remain available.
- Event count-verification failures list all recorded actions for the verified member and action, including nonmatching entries. The reported count still includes only matcher matches. This message-detail change accompanies completeness checks; failure formatting does not re-evaluate matcher predicates.
- Generated count failures now name the member and matchers, list other interactions when that member has no calls, and append an optional `Because:` line. Legacy exception constructors keep their previous text.
- `MissingImposterException.Message` now reports actual arguments and a `Configured setups for <member>:` block with two-space indentation. Descriptions retain original outcomes after partial or full sequence consumption.
- Invocation text now brackets setter values, event handlers and exception values. Getter unused-setup findings include outcome labels such as ` -> Returns`. Matcher `ToString()` descriptions and safe `<unprintable TypeName>` fallbacks are now part of the diagnostic format.
- The new names can conflict with your own code. A type of yours with the name of a new public type, such as `Imposters`, `IImposter`, `IImposterInvocation`, `IInvocationStep`, `InvocationOrder` or `InvocationSequence`, is ambiguous in a file that imports both its namespace and `Imposter.Abstractions`. So is a call on an imposter to your own extension method on `IHaveImposterInstance<T>` with the name and arguments of a new one, such as `Reset()`. A hand-written implementation of a generated builder interface must add the new members.
- In a project that uses `putInTheSameNamespace: false`, call the new helpers as `Imposter.Abstractions.Imposters` (see [Ordered verification](ordered-verification.md)).

!!! note "Performance is a tradeoff"
    Global entry ordering adds sequence metadata and an atomic increment. Segmented setter and event history reduces amortized allocation for longer histories but allocates a segment on the first interaction. Later completeness and diagnostic features also add setup and construction state. These APIs do not promise unchanged latency or first-call allocation. See [allocation measurements and limitations](invocation-contention.md) and the [history allocation ceilings](invocation-history.md#performance-costs).
