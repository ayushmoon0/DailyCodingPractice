# DailyCodingPractice

A collection of small C# console programs for practicing programming fundamentals and object-oriented concepts. The examples are organized by topic and are part of one .NET console project.

## Requirements

- .NET 10 SDK
- Windows PowerShell for the `RunActiveCs.ps1` helper (optional)
- Visual Studio on Windows for the `RunActiveCs.cmd` wrapper (optional)

There are no external NuGet package dependencies.

## Build and run

From the repository root, build the solution:

```powershell
dotnet build .\DailyCodingPractice.slnx
```

Run the project with its configured startup program (`DailyCodingPractice.Abstraction.TemperatureApp`):

```powershell
dotnet run --project .\DailyCodingPractice\DailyCodingPractice.csproj
```

### Run an individual example

The project contains many example classes, so its startup object is configured to one example by default. To compile and run a different example, use the helper script with the path to its `.cs` file and the project directory:

```powershell
.\RunActiveCs.ps1 `
  -SourceFile .\DailyCodingPractice\Methods\Day1\Addition.cs `
  -ProjectDir .\DailyCodingPractice
```

The script derives the startup object from the source file's namespace and filename, builds the project with that startup object, then runs the compiled program. On Windows, the optional command wrapper initializes the Visual Studio developer environment before calling the same script:

```powershell
.\RunActiveCs.cmd -SourceFile ".\DailyCodingPractice\Methods\Day1\Addition.cs" -ProjectDir ".\DailyCodingPractice"
```

## Topics

Examples are grouped into these directories under `DailyCodingPractice/`:

- **Abstraction** — abstract types and implementations
- **Arrays** — array traversal, searching, and frequency/counting exercises
- **Assignment1** — introductory arithmetic, conditions, loops, and small programs
- **ConstructorOverloading** — constructor overload examples
- **Encapsulation** — classes, instances, fields, and static/non-static members
- **Entities** — simple model classes
- **Inheritance** — base and derived classes, constructors, and inherited behavior
- **Methods** — parameters, return values, references, tuples, and method exercises
- **OperatorOverloading** — custom operator examples
- **Properties** — property-related exercises

Most source files are independent demonstrations. Choose the file matching the concept you want to practice and run it using the helper script above.
