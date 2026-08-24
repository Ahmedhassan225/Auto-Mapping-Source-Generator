# Auto-Mapping-Source-Generator
This project demonstrates how to build a C# Incremental Source Generator that automatically generates high-performance object-to-object mapping code at compile time.  Instead of using runtime reflection-based tools (like AutoMapper), developers annotate DTO classes with mapping attributes, and the generator produces:

- A static `ObjectMapper` class with strongly-typed `Map` methods for every pair of `[Map]`-annotated classes
- Property-by-property assignments matched by name and type — no reflection, no runtime overhead
- Output you can inspect: the generated code is emitted under `Generated/` in the consuming project

## Structure

```
Mapper.SourceGen/
├── src/
│   ├── Mapper.SourceGen/               # The incremental source generator
│   └── Mapper.SourceGen.Abstractions/  # The [Map] attribute consumers reference
└── samples/
    └── Mapper.Sample/                  # Console app demonstrating the generator
```

## Usage

Annotate the classes you want mapped:

```csharp
using Mapper.SourceGen.Abstractions;

[Map]
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}

[Map]
public class UserDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
```

The generator emits mapping methods for every pair of annotated classes:

```csharp
UserDto dto = ObjectMapper.Map(user);
User back = ObjectMapper.Map(dto);
```

## Run the sample

```
dotnet run --project Mapper.SourceGen/samples/Mapper.Sample
```
