# Cheat Sheet

Quick reference for common operations.

## Create Imposter

```csharp
// C# 14+
var imp = IMyService.Imposter();
var svc = imp.Instance();

// C# 9–13
var imp2 = new IMyServiceImposter();
var svc2 = imp2.Instance();
```

## Mode

```csharp
var implicitImposter = new IMyServiceImposter(ImposterMode.Implicit);
var explicitImposter = new IMyServiceImposter(ImposterMode.Explicit);
```

## Methods

```csharp
// Return values
imp.GetNumber().Returns(42);
imp.GetNumber().Returns(() => 42);

// Sequencing
imp.GetNumber().Returns(1).Then().Returns(2).Then().Throws<InvalidOperationException>();

// Arguments
imp.Increment(Arg<int>.Any()).Returns(v => v + 1);
imp.Increment(Arg<int>.Is(x => x > 10)).Returns(100);
imp.Increment(5).Returns(50); // implicit Arg<int>
imp.Add(Arg.Any, Arg.Any).Returns(99); // untyped wildcard shorthand

// Ref/Out/In
imp.GenericAllRefKind(OutArg<int>.Any(), Arg<string>.Any(), Arg<double>.Any(), Arg<bool[]>.Any())
   .Returns((out int o, ref string r, in double d, bool[] a) => { o = 5; return 99; })
   .Callback((out int o, ref string r, in double d, bool[] a) => { o = 5; });

// Async
imp.GetNumberAsync().ReturnsAsync(42);
imp.DoWorkAsync().Returns(Task.CompletedTask);

// Throw
imp.GetNumber().Throws<InvalidOperationException>();

// Verify
svc.Increment(1);
imp.Increment(Arg<int>.Any()).Called(Count.AtLeast(1));
```

## Properties

```csharp
imp.Age.Getter().Returns(33);
imp.Age.Setter(Arg<int>.Any()).Callback(v => { });
imp.Age.Setter(Arg<int>.Any()).Called(Count.Once());
```

## Indexers

```csharp
imp[Arg<int>.Is(k => k > 0)].Getter().Returns(10);
imp[Arg<int>.Any()].Setter().Callback((i, v) => { });
```

## Events

```csharp
EventHandler h = (s, e) => { };
svc.SomethingHappened += h;
imp.SomethingHappened.Subscribed(Arg<EventHandler>.Is(h), Count.Once());
imp.SomethingHappened.Raise(this, EventArgs.Empty);
```

## Verification

```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/CheatSheet/CheatSheetTests.cs#L19"}
// Recorded calls, in the order they were made
var calls = imp.Increment(Arg<int>.Any()).Invocations; // typed: calls[1].Value
var all = imp.Invocations();                           // all members except property getters
int count = imp.Increment(Arg<int>.Is(x => x > 10)).CallCount();
```

```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/CheatSheet/CheatSheetTests.cs#L31"}
// Name a matcher and give a reason for the failure message
imp.Increment(Arg<int>.Is(x => x > 10).Describe("more than 10"))
    .Called(Count.Once(), "large values are incremented once");
```

```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/CheatSheet/CheatSheetTests.cs#L45"}
// Completeness
imp.VerifyNoInteractions();                   // no calls at all
imp.Increment(5).Returns(50).Lenient();       // optional setup
imp.GetNumber().Called(Count.Any);            // any number of calls is fine
imp.VerifyNoOtherCalls();                     // every call was verified
imp.VerifyAllSetupsUsed();                    // every setup that isn't lenient was used
Imposters.VerifyNoOtherCalls(imp, other);     // several imposters at once
```

```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/CheatSheet/CheatSheetTests.cs#L69"}
// Order, across members and imposters
var subscribed = imp.SomethingHappened.Subscribed(Arg<EventHandler>.Is(h));
Imposters.InOrder().Then(subscribed).Then(imp.Increment(1)).Verify();
```

See [Verification](verification.md), [Verification completeness](verification-completeness.md), [Ordered verification](ordered-verification.md) and [Failure messages](failure-messages.md).

## Clear and Reset

```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/CheatSheet/CheatSheetTests.cs#L81"}
imp.ClearInvocations(); // forget the calls, keep the setups
imp.Reset();            // forget the calls, setups and stored values
```

## Base Implementation

```csharp
imp.DoWork(Arg<int>.Any()).UseBaseImplementation();
imp.Age.Getter().UseBaseImplementation();
```
