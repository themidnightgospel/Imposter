# Failure messages

Describe a matcher when its meaning matters in a failing test. A reason on `Called(count, because)` explains the expectation. Null or empty reasons are omitted.

!!! note "Minimum C# version"
    These examples require C# 9 or later; C# 14 additionally supports the `Target.Imposter()` factory.

!!! example "Explain a failed expectation"
    === "C# 14"

        ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/FailureMessagesTests.cs#L70"}
        var imposter = IDiagnosticMessages.Imposter();
        var failure = Should.Throw<VerificationFailedException>(() =>
            imposter
                .Hello(Arg<string>.Any(), Arg<int>.Is(x => x > 10).Describe("greater than 10"))
                .Called(Count.Once(), "a greeting should be repeated")
        );
        failure.Expected.ShouldContain("greater than 10");
        failure.Message.ShouldContain("a greeting should be repeated");
        ```

    === "C# 9-13"

        ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/FailureMessagesTests.cs#L72"}
        var imposter = new IDiagnosticMessagesImposter();
        var failure = Should.Throw<VerificationFailedException>(() =>
            imposter
                .Hello(Arg<string>.Any(), Arg<int>.Is(x => x > 10).Describe("greater than 10"))
                .Called(Count.Once(), "a greeting should be repeated")
        );
        failure.Expected.ShouldContain("greater than 10");
        failure.Message.ShouldContain("a greeting should be repeated");
        ```

!!! tip "Descriptions do not change matching"
    `Describe` returns a new matcher without mutating a shared `Any()` matcher. `SpanArg<T>` and `ReadOnlySpanArg<T>` also support descriptions. Describing a matcher does not evaluate its predicate or comparer.

Default descriptions include `any`, `<value>`, `<predicate>`, `not <description>` and membership lists such as `in [<1>, <2>]`. Span equality matchers display captured elements.

## Missing setup

`MissingImposterException.ConfiguredSetups` lists original configured outcomes, including partly or fully consumed sequences. Bare verification handles are not setups.

!!! example "Actual arguments beside configured outcomes"
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/FailureMessagesTests.cs#L14"}
    var sut = new IGreeterImposter(ImposterMode.Explicit);
    sut.Hello("Ann", Arg<int>.Any()).Throws(new InvalidOperationException());
    sut.Hello(
            Arg<string>.Any(),
            Arg<int>.Is(value => value > 10).Describe("greater than 10")
        )
        .Returns("first")
        .Then()
        .Throws<InvalidOperationException>();
    var failure = Should.Throw<MissingImposterException>(() =>
        sut.Instance().Hello("Bob", 2)
    );
    ```

    ```text
    No setup matched Hello(name: <Bob>, times: <2>).
    Configured setups for Hello:
      Hello(name: any, times: greater than 10) -> Returns, Throws<InvalidOperationException>
      Hello(name: <Ann>, times: any) -> Throws
    ```

## Failed count

`VerificationFailedException.Expected` gives the member and matcher expectation. `PerformedInvocations` retains the relevant history. When this member has no calls, other recorded interactions appear in entry order; when it has calls with different arguments, the message stays scoped to its own history.

!!! example "An expectation with no calls to its member"
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/FailureMessagesTests.cs#L43"}
    var sut = new IGreeterImposter();
    sut.Instance().Goodbye("Ann");
    var failure = Should.Throw<VerificationFailedException>(() =>
        sut.Hello(
                Arg<string>.Any(),
                Arg<int>.Is(value => value > 10).Describe("greater than 10")
            )
            .Called(Count.Once())
    );
    ```

    ```text
    Expected Hello(name: any, times: greater than 10) exactly 1 time(s), performed 0 times.
    Performed invocations of Hello: none.
    Other interactions on IGreeterImposter:
      Goodbye(name: <Ann>)
    ```

Event verification failures list all recorded entries for the member/action, including nonmatching entries, while the actual count stays matcher-filtered. Formatting does not re-evaluate the predicate.

Text is built on failure. Formatting does not run configured factories, callbacks or matcher predicates. Original outcome descriptions retain outcome kinds and exception names without capturing delegates or returned values. User `ToString()` failures produce `<unprintable TypeName>` while preserving the intended verification/missing-setup exception.

## Failed completeness check

The examples use `IRepositoryExample`, an interface with `void Save(int id)` and `string Load(int id)`, and `IOrderedExample`, with `void Save(int id)`.

`VerifyNoOtherCalls()`, `VerifyNoInteractions()` and `VerifyAllSetupsUsed()` list what they found:

!!! example "A call that no check covered"
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/CompletenessFailureMessagesTests.cs#L15"}
    var imposter = new IRepositoryExampleImposter();
    imposter.Instance().Save(42);

    imposter.VerifyNoOtherCalls(); // throws
    ```

    ```text
    Expected No uncovered interactions
    Uncovered interactions:
    Save(id: <42>)
    ```

!!! example "A setup that no call used"
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/CompletenessFailureMessagesTests.cs#L34"}
    var imposter = new IRepositoryExampleImposter();
    imposter.Load(1).Returns("first").Then().Throws<InvalidOperationException>();

    imposter.VerifyAllSetupsUsed(); // throws
    ```

    ```text
    Expected All configured setups used
    Unused setups:
    Load(id: <1>) -> Returns, Throws<InvalidOperationException>
    ```

A property is listed by its fully qualified name. Its reads appear as a count, such as `Sample.IUser.Age (getter): 2 uncovered read(s)`.

The findings are grouped by member. To see the calls in the order they were made, use `imposter.Invocations()`, which leaves out property reads.

The `Imposters` helpers check all their imposters before they throw. Each finding starts with the imposter's type and its position in the argument list:

!!! example "Several imposters"
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/CompletenessFailureMessagesTests.cs#L53"}
    var repository = new IRepositoryExampleImposter();
    var audit = new IRepositoryExampleImposter();
    repository.Instance().Save(42);
    audit.Instance().Load(3);

    Imposters.VerifyNoOtherCalls(repository, audit); // throws
    ```

    ```text
    Expected No uncovered interactions
    Uncovered interactions:
    IRepositoryExampleImposter #1: Save(id: <42>)
    IRepositoryExampleImposter #2: Load(id: <3>) => <null>
    ```

## Failed order

An arrow marks the first step without a matching call after the previous step's. Below the steps are all recorded interactions of the imposters involved, in entry order. Here the number after an imposter's type is the order in which the steps first use it.

!!! example "Calls made in another order"
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/FailureMessages/CompletenessFailureMessagesTests.cs#L75"}
    var repository = new IOrderedExampleImposter();
    var audit = new IOrderedExampleImposter();
    audit.Instance().Save(2);
    repository.Instance().Save(1);

    Imposters.InOrder().Then(repository.Save(1)).Then(audit.Save(2)).Verify(); // throws
    ```

    ```text
    Expected Interactions in order:
         1. Save(id: <1>)
      -> 2. Save(id: <2>)
    Recorded interactions:
    IOrderedExampleImposter #2: Save(id: <2>)
    IOrderedExampleImposter #1: Save(id: <1>)
    ```

!!! warning "Exact message assertions change"
    Generated verifiers use the new member/matcher message format. Legacy exception constructors remain available with their original count text. See [Release notes](release-notes.md) for all changed message details.

!!! info "Next steps"
    Read [Verification](verification.md), [Verification completeness](verification-completeness.md), or [Ordered verification](ordered-verification.md).
