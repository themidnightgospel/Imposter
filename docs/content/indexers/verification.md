# Indexer Verification

## Setter verification

!!! example
    ```csharp
    service[1] = 10;
    service[2] = 20;

    imposter[Arg<int>.Any()].Setter().Called(Count.AtLeast(2));
    imposter[Arg<int>.Is(2)].Setter().Called(Count.Once());
    ```

## Getter verification

!!! example
    ```csharp
    var _ = service[1];
    imposter[Arg<int>.Any()].Getter().Called(Count.Once());
    ```

## Recorded accesses

`Invocations` returns the matching reads or writes with their keys and values, and both accessors can be steps of an [ordered verification](../ordered-verification.md):

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/InvocationHistory/MemberInvocationHistoryTests.cs#L49"}
    var imposter = new IMyServiceImposter();
    var service = imposter.Instance();
    service[1] = 10;
    var value = service[1];

    var writes = imposter[Arg<int>.Any()].Setter().Invocations; // writes[0].Key, writes[0].Value
    var reads = imposter[Arg<int>.Any()].Getter().Invocations;  // reads[0].Key, reads[0].Result

    Imposters.InOrder().Then(imposter[1].Setter()).Then(imposter[1].Getter()).Verify();
    ```

## Failures

When verification fails, `VerificationFailedException` is thrown with the message:

!!! example
    ```
    Expected {memberAndMatchers} {expectedCount}, performed {actualCount} times.
    ```

Examples:

!!! example
    ```csharp
    // Setter expected once for index 2, but no matching write occurred
    imposter[Arg<int>.Is(2)].Setter().Called(Count.Once());
    // Throws with the member/matcher expectation, actual count and recorded member history.

    // Getter expected at least 2 reads, but only 1
    var _ = service[1];
    imposter[Arg<int>.Any()].Getter().Called(Count.AtLeast(2));
    // Throws with the member/matcher expectation, actual count and recorded member history.
    ```

Use `Called(count, because)` to append a reason; `because` accepts null. See [Failure messages](../failure-messages.md) for complete examples, missing-setup diagnostics and other-interaction listings.
