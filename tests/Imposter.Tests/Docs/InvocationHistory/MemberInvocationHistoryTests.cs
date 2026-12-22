using System;
using System.Collections.Generic;
using Imposter.Abstractions;
using Imposter.Tests.Features.Docs.GettingStarted;
using Imposter.Tests.Features.PropertyImpersonation;
using Shouldly;
using Xunit;

namespace Imposter.Tests.Docs.InvocationHistory
{
    public class MemberInvocationHistoryTests
    {
        [Fact]
        public void GivenMethodCalls_WhenDeclaringTheRecordType_ShouldReadCapturedValues()
        {
            var imposter = new IHistoryExampleImposter();
            imposter.Instance().Hello("Ann", 1);

            IReadOnlyList<IHistoryExampleImposter.HelloInvocation> calls = imposter
                .Hello(Arg<string>.Any(), Arg<int>.Any())
                .Invocations;
            calls[0].Name.ShouldBe("Ann");
            calls[0].Member.ShouldBe("Hello");
        }

        [Fact]
        public void GivenPropertyWrites_WhenReadingHistoryAndOrder_ShouldExposeValues()
        {
            var imposter = new IPropertySetupSutImposter();
            var service = imposter.Instance();
            service.Age = 33;
            service.Age = 34;

            IReadOnlyList<IPropertySetupSutImposter.AgeSetterInvocation> writes = imposter
                .Age.Setter(Arg<int>.Any())
                .Invocations;
            writes[1].Value.ShouldBe(34);
            writes[1].Member.ShouldBe("Age");
            Imposters
                .InOrder()
                .Then(imposter.Age.Setter(33))
                .Then(imposter.Age.Setter(34))
                .Verify();
        }

        [Fact]
        public void GivenIndexerAccesses_WhenReadingHistoryAndOrder_ShouldExposeKeysAndValues()
        {
            var imposter = new IMyServiceImposter();
            var service = imposter.Instance();
            service[1] = 10;
            var value = service[1];

            IReadOnlyList<IMyServiceImposter.IndexerSetterInvocation> writes = imposter[
                Arg<int>.Any()
            ]
                .Setter()
                .Invocations;
            IReadOnlyList<IMyServiceImposter.IndexerGetterInvocation> reads = imposter[
                Arg<int>.Any()
            ]
                .Getter()
                .Invocations;
            writes[0].Key.ShouldBe(1);
            writes[0].Value.ShouldBe(10);
            writes[0].Member.ShouldBe("Indexer (setter)");
            reads[0].Key.ShouldBe(1);
            reads[0].Result.ShouldBe(value);
            reads[0].Member.ShouldBe("Indexer (getter)");
            Imposters.InOrder().Then(imposter[1].Setter()).Then(imposter[1].Getter()).Verify();
        }

        [Fact]
        public void GivenEventActions_WhenReadingHistory_ShouldExposeHandlers()
        {
            var imposter = new IMyServiceImposter();
            var service = imposter.Instance();
            EventHandler h = (s, e) => { };
            service.SomethingHappened += h;
            service.SomethingHappened -= h;

            imposter.SomethingHappened.Subscriptions[0].Handler.ShouldBeSameAs(h);
            imposter.SomethingHappened.Unsubscriptions[0].Handler.ShouldBeSameAs(h);
            imposter.SomethingHappened.Unsubscriptions[0].IsSubscription.ShouldBeFalse();
        }
    }
}
