using System;
using Imposter.Abstractions;
using Imposter.Tests.Features.Docs.GettingStarted;
using Shouldly;
using Xunit;

namespace Imposter.Tests.Docs.CheatSheet
{
    public class CheatSheetTests
    {
        [Fact]
        public void GivenRecordedCalls_WhenReadingHistory_ShouldExposeTypedAndCombinedRecords()
        {
            var imp = new IMyServiceImposter();
            var svc = imp.Instance();
            svc.Increment(1);
            svc.Increment(20);

            var calls = imp.Increment(Arg<int>.Any()).Invocations;
            calls[1].Value.ShouldBe(20);
            imp.Invocations().Count.ShouldBe(2);
            imp.Increment(Arg<int>.Is(x => x > 10)).CallCount().ShouldBe(1);
        }

        [Fact]
        public void GivenDescribedMatcherAndReason_WhenVerificationFails_ShouldShowBoth()
        {
            var imp = new IMyServiceImposter();

            var failure = Should.Throw<VerificationFailedException>(() =>
                imp.Increment(Arg<int>.Is(x => x > 10).Describe("more than 10"))
                    .Called(Count.Once(), "large values are incremented once")
            );

            failure.Message.ShouldContain("more than 10");
            failure.Message.ShouldContain("Because: large values are incremented once");
        }

        [Fact]
        public void GivenCoveredCallsAndOptionalSetup_WhenCheckingCompleteness_ShouldPass()
        {
            var imp = new IMyServiceImposter();
            var other = new IMyServiceImposter();
            var svc = imp.Instance();
            imp.VerifyNoInteractions();

            imp.Increment(1).Returns(2);
            imp.Increment(5).Returns(50).Lenient();
            svc.Increment(1);
            svc.GetNumber();

            imp.Increment(1).Called(Count.Once());
            Should.Throw<VerificationFailedException>(() => imp.VerifyNoOtherCalls());
            imp.GetNumber().Called(Count.Any);
            imp.VerifyNoOtherCalls();
            imp.VerifyAllSetupsUsed();
            Imposters.VerifyNoOtherCalls(imp, other);
        }

        [Fact]
        public void GivenOrderedCalls_WhenVerifyingOrder_ShouldPass()
        {
            var imp = new IMyServiceImposter();
            var svc = imp.Instance();
            EventHandler h = (s, e) => { };
            svc.SomethingHappened += h;
            svc.Increment(1);

            var subscribed = imp.SomethingHappened.Subscribed(Arg<EventHandler>.Is(h));
            Imposters.InOrder().Then(subscribed).Then(imp.Increment(1)).Verify();
        }

        [Fact]
        public void GivenUsedImposter_WhenClearingAndResetting_ShouldKeepThenDropSetups()
        {
            var imp = new IMyServiceImposter();
            var svc = imp.Instance();
            imp.GetNumber().Returns(42);
            svc.GetNumber();

            imp.ClearInvocations();
            imp.VerifyNoInteractions();
            svc.GetNumber().ShouldBe(42);

            imp.Reset();
            imp.VerifyNoInteractions();
            svc.GetNumber().ShouldBe(0);
        }
    }
}
