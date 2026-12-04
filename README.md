[![CI](https://github.com/urbanoanderson/coding-challenges/actions/workflows/ci.yml/badge.svg)](https://github.com/urbanoanderson/coding-challenges/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-13-239120?logo=csharp)
[![License: Unlicense](https://img.shields.io/badge/license-Unlicense-blue.svg)](LICENSE.txt)

# Coding Challenges

A collection of C# implementations for algorithms, data structures, and programming challenges from sources such as [HackerRank](https://www.hackerrank.com/), [Codility](https://www.codility.com/), and books.

The repository is intended for algorithm practice and experimentation with unit testing and test-driven development. Solutions prioritize learning and clarity and may not always be optimal.

## Project structure

- `Algorithms/` contains searching, graph, and sorting algorithms.
- `DataStructures/` contains common data structure implementations.
- `Solutions/` contains solutions to individual coding challenges.
- `Common/` contains shared test and utility helpers.

Implementation and NUnit test files are kept together and use the `_Tests.cs` suffix for tests.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git

## Setup

```powershell
git clone https://github.com/urbanoanderson/coding-challenges.git
cd coding-challenges
dotnet restore
dotnet build
```

## Running tests

Run all tests:

```powershell
dotnet test
```

Run a single test class or method by matching its fully qualified name:

```powershell
dotnet test --filter "FullyQualifiedName~CodingChallenges.Solutions.ArrayManipulation.ChallengeSolution_Tests"
dotnet test --filter "FullyQualifiedName~CodingChallenges.Solutions.ArrayManipulation.ChallengeSolution_Tests.Tests"
```

The first command runs the class; the second narrows the run to its `Tests` method. Test case sources may cause one method to execute several cases.

## Adding a challenge or solution

1. Choose the appropriate folder: `Algorithms/`, `DataStructures/`, or `Solutions/`.
2. For a coding challenge, run the VS Code task `add-new-challenge` from **Terminal > Run Task**.
3. Enter a challenge name and, optionally, its source URL. The task creates the implementation and test files, updates their namespaces, and opens both files in the editor.
4. Define representative test cases, including edge cases, before or alongside the implementation.
5. Implement the solution and run its focused tests.
6. Run `dotnet test` before opening a pull request.

GitHub Actions builds the project and runs all tests on every push and on pull requests targeting `master`.

## License

This project is released under the [Unlicense](LICENSE.txt).
