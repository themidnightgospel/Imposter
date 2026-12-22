# Property Verification

## Setter verification

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Features/PropertyImpersonation/VerificationTests.cs#L39"}
    service.Age = 33;
    service.Age = 34;

    imposter.Age.Setter(Arg<int>.Any()).Called(Count.AtLeast(2));
    imposter.Age.Setter(Arg<int>.Is(34)).Called(Count.Once());
    ```

## Getter verification

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Features/PropertyImpersonation/VerificationTests.cs#L17"}
    var _ = service.Age;
    imposter.Age.Getter().Called(Count.Once());
    ```

## Recorded writes

`Setter(...).Invocations` returns the matching writes, and a setter can be a step of an [ordered verification](../ordered-verification.md):

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/InvocationHistory/MemberInvocationHistoryTests.cs#L29"}
    var imposter = new IPropertySetupSutImposter();
    var service = imposter.Instance();
    service.Age = 33;
    service.Age = 34;

    var writes = imposter.Age.Setter(Arg<int>.Any()).Invocations;
    var last = writes[1].Value; // 34

    Imposters.InOrder().Then(imposter.Age.Setter(33)).Then(imposter.Age.Setter(34)).Verify();
    ```

Reads are only counted: a getter has no `Invocations` and can't be a step of an order. `Called` still covers its reads for [`VerifyNoOtherCalls()`](../verification-completeness.md).

## Failures

When verification fails, `VerificationFailedException` is thrown with the message:

```
Expected {memberAndMatchers} {expectedCount}, performed {actualCount} times.
```

Examples:

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Features/PropertyImpersonation/VerificationTests.cs#L30"}
    // Setter expected once for value 34, but no matching write occurred
    imposter.Age.Setter(Arg<int>.Is(34)).Called(Count.Once());
    // Throws with the member/matcher expectation, actual count and recorded member history.

    // Getter expected at least 2 reads, but only 1
    var _ = service.Age;
    imposter.Age.Getter().Called(Count.AtLeast(2));
    // Throws with the expectation and the number of recorded reads.
    ```

Tips
- Use `Arg<T>` matchers to target specific values.
- Read `Setter(...).Invocations` when you need the values that were written.

Use `Called(count, because)` to append a reason; `because` accepts null. See [Failure messages](../failure-messages.md) for complete examples, missing-setup diagnostics and other-interaction listings.
