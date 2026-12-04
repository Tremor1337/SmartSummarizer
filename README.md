# SmartSummarizer

A .NET 8 console example of the Strategy design pattern. The application collects integer data, reports minimum and maximum values, then switches its summarisation strategy at runtime to calculate an average.

## Features

- Encapsulated number collection through `DataAnalyser`
- Pluggable `SummaryStrategy` abstraction
- Minimum/maximum summary strategy
- Average summary strategy
- Runtime strategy switching
- Demonstration using generated random numbers

## Technology

- C#
- .NET 8
- SDK-style project

## Project structure

```text
SmartSummarizer/        Console application
  DataAnalyser.cs       Context that owns data and the active strategy
  SummaryStrategy.cs    Strategy abstraction
  MinMaxSummary.cs      Minimum/maximum implementation
  AverageSummary.cs     Average implementation
  Program.cs            Demonstration entry point
```

## Run

```bash
dotnet run --project SmartSummarizer/SmartSummarizer.csproj
```

The program prints the generated values, reports their minimum and maximum, adds more values, and switches to the average strategy.

## Scope

This is a focused design-pattern exercise. Input persistence, a graphical interface, and production data validation are outside the current scope.

## Author

Redwan Ibney Hasan

