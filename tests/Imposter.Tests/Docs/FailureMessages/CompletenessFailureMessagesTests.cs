using System;
using Imposter.Abstractions;
using Imposter.Tests.Docs.OrderedVerification;
using Imposter.Tests.Docs.VerificationCompleteness;
using Shouldly;
using Xunit;

namespace Imposter.Tests.Docs.FailureMessages
{
    public class CompletenessFailureMessagesTests
    {
        [Fact]
        public void GivenUncoveredCall_WhenVerifyingNoOtherCalls_ShouldMatchDocumentedMessage()
        {
            var imposter = new IRepositoryExampleImposter();
            imposter.Instance().Save(42);

            var failure = Should.Throw<VerificationFailedException>(() =>
                imposter.VerifyNoOtherCalls()
            );

            failure.Message.ShouldBe(
                Lines(
                    "Expected No uncovered interactions",
                    "Uncovered interactions:",
                    "Save(id: <42>)"
                )
            );
        }

        [Fact]
        public void GivenUnusedSetup_WhenVerifyingAllSetupsUsed_ShouldMatchDocumentedMessage()
        {
            var imposter = new IRepositoryExampleImposter();
            imposter.Load(1).Returns("first").Then().Throws<InvalidOperationException>();

            var failure = Should.Throw<VerificationFailedException>(() =>
                imposter.VerifyAllSetupsUsed()
            );

            failure.Message.ShouldBe(
                Lines(
                    "Expected All configured setups used",
                    "Unused setups:",
                    "Load(id: <1>) -> Returns, Throws<InvalidOperationException>"
                )
            );
        }

        [Fact]
        public void GivenSeveralImposters_WhenVerifyingNoOtherCalls_ShouldPrefixArgumentPosition()
        {
            var repository = new IRepositoryExampleImposter();
            var audit = new IRepositoryExampleImposter();
            repository.Instance().Save(42);
            audit.Instance().Load(3);

            var failure = Should.Throw<VerificationFailedException>(() =>
                Imposters.VerifyNoOtherCalls(repository, audit)
            );

            failure.Message.ShouldBe(
                Lines(
                    "Expected No uncovered interactions",
                    "Uncovered interactions:",
                    "IRepositoryExampleImposter #1: Save(id: <42>)",
                    "IRepositoryExampleImposter #2: Load(id: <3>) => <null>"
                )
            );
        }

        [Fact]
        public void GivenCallsInAnotherOrder_WhenVerifyingOrder_ShouldMarkTheUnmatchedStep()
        {
            var repository = new IOrderedExampleImposter();
            var audit = new IOrderedExampleImposter();
            audit.Instance().Save(2);
            repository.Instance().Save(1);

            var failure = Should.Throw<VerificationFailedException>(() =>
                Imposters.InOrder().Then(repository.Save(1)).Then(audit.Save(2)).Verify()
            );

            failure.Message.ShouldBe(
                Lines(
                    "Expected Interactions in order:",
                    "     1. Save(id: <1>)",
                    "  -> 2. Save(id: <2>)",
                    "Recorded interactions:",
                    "IOrderedExampleImposter #2: Save(id: <2>)",
                    "IOrderedExampleImposter #1: Save(id: <1>)"
                )
            );
        }

        private static string Lines(params string[] lines) =>
            string.Join(Environment.NewLine, lines);
    }
}
