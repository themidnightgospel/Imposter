# Implicit vs Explicit Modes

How `ImposterMode` affects methods, properties, and indexers when no setup exists.

## Methods

Target type used in examples:

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Features/Docs/Methods/ImposterModes/ImposterModesTests.cs#L8"}
    using Imposter.Abstractions;

    [assembly: GenerateImposter(typeof(IMyService))]

    public interface IMyService
    {
        int GetNumber();
        System.Threading.Tasks.Task<int> GetNumberAsync();
    }
    ```

### Implicit mode (methods)

Methods without setups are implicitly stubbed and return `default(T)`.

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Features/Docs/Methods/ImposterModes/ImposterModesTests.cs#L20"}
    var imposter = new IMyServiceImposter(ImposterMode.Implicit);
    var service = imposter.Instance();

    // Method without a setup => default(int) == 0
    int n = service.GetNumber(); // 0

    // Add a setup and the call returns your value
    imposter.GetNumber().Returns(42);
    service.GetNumber(); // 42

    // Async methods
    imposter.GetNumberAsync().ReturnsAsync(7);
    var v = await service.GetNumberAsync(); // 7
    ```

### Explicit mode (methods)

Missing setups throw an exception so unintended calls are caught. A setup counts only once it has an outcome: `Returns`, `ReturnsAsync`, `Throws`, `ThrowsAsync` or `UseBaseImplementation`, or `Callback` for a void method. Selecting a method without one, for example to verify it with `Called`, doesn't allow its calls. For a void method, allow calls with an empty `Callback`.

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Features/Docs/Methods/ImposterModes/ImposterModesTests.cs#L42"}
    var imposter = new IMyServiceImposter(ImposterMode.Explicit);
    var service = imposter.Instance();

    // No setup -> throws MissingImposterException
    Should.Throw<MissingImposterException>(() => service.GetNumber());

    // Add a setup -> call succeeds
    imposter.GetNumber().Returns(42);
    service.GetNumber(); // 42
    ```

!!! tip "Pro tip"
    Default to `Explicit` in unit tests to catch missing setups early. Use `Implicit` in spike/prototyping code where default results are acceptable.

## Properties

In Implicit mode, a property without setups works like an auto-property: it reads as `default(T)` until it's set, and then as the last value set. If a class target has a base getter for it, it reads as that getter's value until it's set. Once the getter has `Returns`, `Throws` or `UseBaseImplementation`, reads no longer return the value set. A property of a custom `ref struct` type doesn't keep its value (see [Ref struct properties](properties/index.md#ref-struct-properties)).

In Explicit mode, missing setups throw `MissingImposterException`. A setter counts as set up once it has a `Callback`, or `UseBaseImplementation` on a class; `Setter(...)` alone, or with only `Called`, doesn't allow sets. Indexer setters follow the same rule.

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/ImplicitVsExplicit/AccessorModesTests.cs#L15"}
    var imposter = new IPropertySetupSutImposter(ImposterMode.Implicit);
    var sut = imposter.Instance();

    // No setup and nothing set yet => default(int) == 0
    int n = sut.Age; // 0

    // No setter setup => the property keeps the value
    sut.Age = 10;
    n = sut.Age; // 10
    ```

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/ImplicitVsExplicit/AccessorModesTests.cs#L30"}
    var imposter = new IPropertySetupSutImposter(ImposterMode.Explicit);
    var sut = imposter.Instance();

    // No getter setup -> MissingImposterException
    // sut.Age; // throws

    // No setter setup -> MissingImposterException
    // sut.Age = 10; // throws
    ```

## Indexers

Indexers follow the same rules for each key: in Implicit mode, a key without setups reads as `default(T)`, or as the base getter's value if a class target has one, until it's set. Unlike a property setter, an indexer setter with a matching `Callback` runs the callback without keeping the value. Explicit mode throws when no setup matches. A getter counts as set up once it has `Returns`, `Throws` or `UseBaseImplementation`; a `Callback` alone doesn't allow reads in Explicit mode.

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/ImplicitVsExplicit/AccessorModesTests.cs#L40"}
    var imposter = new IIndexerSetupSutImposter(ImposterMode.Implicit);
    var sut = imposter.Instance();

    // No setup and nothing set yet => default(int) == 0
    int value = sut[1]; // 0

    // No setter setup => the indexer keeps the value for this key
    sut[1] = 10;
    value = sut[1]; // 10
    ```

!!! example
    ```csharp {data-gh-link="https://github.com/themidnightgospel/Imposter/blob/master/tests/Imposter.Tests/Docs/ImplicitVsExplicit/AccessorModesTests.cs#L51"}
    var imposter = new IIndexerSetupSutImposter(ImposterMode.Explicit);
    var sut = imposter.Instance();

    // No getter setup -> MissingImposterException
    // var value = sut[1]; // throws

    // No setter setup -> MissingImposterException
    // sut[1] = 10; // throws
    ```

