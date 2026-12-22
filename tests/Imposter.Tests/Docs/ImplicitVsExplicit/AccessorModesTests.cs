using Imposter.Abstractions;
using Imposter.Tests.Features.ClassImpersonation.Suts;
using Imposter.Tests.Features.IndexerImpersonation;
using Imposter.Tests.Features.PropertyImpersonation;
using Shouldly;
using Xunit;

namespace Imposter.Tests.Docs.ImplicitVsExplicit
{
    public class AccessorModesTests
    {
        [Fact]
        public void GivenImplicitMode_WhenPropertyHasNoSetup_ShouldStoreAssignedValue()
        {
            var imposter = new IPropertySetupSutImposter(ImposterMode.Implicit);
            var sut = imposter.Instance();

            sut.Age.ShouldBe(0);
            sut.Age = 10;
            sut.Age.ShouldBe(10);

            imposter.Age.Getter().Returns(33);
            sut.Age = 11;
            sut.Age.ShouldBe(33);
        }

        [Fact]
        public void GivenExplicitMode_WhenPropertyHasNoSetup_ShouldThrow()
        {
            var imposter = new IPropertySetupSutImposter(ImposterMode.Explicit);
            var sut = imposter.Instance();

            Should.Throw<MissingImposterException>(() => sut.Age);
            Should.Throw<MissingImposterException>(() => sut.Age = 10);
        }

        [Fact]
        public void GivenImplicitMode_WhenIndexerHasNoSetup_ShouldStoreAssignedValue()
        {
            var imposter = new IIndexerSetupSutImposter(ImposterMode.Implicit);
            var sut = imposter.Instance();

            sut[1].ShouldBe(0);
            sut[1] = 10;
            sut[1].ShouldBe(10);
        }

        [Fact]
        public void GivenExplicitMode_WhenIndexerHasNoSetup_ShouldThrow()
        {
            var imposter = new IIndexerSetupSutImposter(ImposterMode.Explicit);
            var sut = imposter.Instance();

            Should.Throw<MissingImposterException>(() => sut[1]);
            Should.Throw<MissingImposterException>(() => sut[1] = 10);
        }

        [Fact]
        public void GivenSetterCallback_WhenAssigning_ShouldStorePropertyButNotIndexerValue()
        {
            var property = new IPropertySetupSutImposter();
            property.Age.Setter(Arg<int>.Any()).Callback(_ => { });
            property.Instance().Age = 10;
            property.Instance().Age.ShouldBe(10);

            var indexer = new IIndexerSetupSutImposter();
            indexer[Arg<int>.Any()].Setter().Callback((_, _) => { });
            indexer.Instance()[1] = 10;
            indexer.Instance()[1].ShouldBe(0);
        }

        [Fact]
        public void GivenClassTarget_WhenGetterHasNoSetup_ShouldReadBaseValue()
        {
            new ClassWithVirtualPropertyImposter()
                .Instance()
                .VirtualPropertyWithInitializer.ShouldBe("initial-value");
            new ClassWithMultiParameterIndexerImposter()
                .Instance()
                .ReadValue(1, "missing")
                .ShouldBe(-1);
        }
    }
}
