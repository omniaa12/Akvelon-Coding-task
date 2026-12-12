# Akvelon Coding Task — FizzBuzz Detector

C# implementation of a text-processing FizzBuzz variant, with unit tests.

## What it does

Given an input string (7–100 characters), every 3rd word is replaced with `Fizz`, every 5th with `Buzz`, and every 15th with `FizzBuzz`. Leading/trailing punctuation around a word is preserved, and pure-punctuation tokens are skipped. The result returns both the transformed string and the count of replacements.

Invalid input is rejected explicitly: `null` throws `ArgumentNullException`, and out-of-range lengths throw `ArgumentException`.

## Projects

- `FizzBuzz` — `FizzBuzzDetector` logic and `FizzBuzzResult`
- `FizzBuzz.Tests` — xUnit tests covering validation, the example string, punctuation handling, and token skipping

## Run the tests

```bash
dotnet test
```

## Tech stack

C# · .NET · xUnit
