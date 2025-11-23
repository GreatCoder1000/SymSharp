# Introduction

Welcome to **SymSharp** — a C# library for symbolic mathematics.

SymSharp lets you:
- Build and manipulate algebraic expressions
- Perform symbolic differentiation
- Simplify expressions
- Generate readable math output

## Why SymSharp?

- **Math + C#**: Designed for developers who want symbolic math directly in .NET.
- **Lightweight**: No heavy dependencies, just clean symbolic manipulation.
- **Extensible**: Add your own functions, operators, and rules.

## Example

```csharp
using SymSharp;

var y = SymFactory.FromString("2x+3");
var derivative = y.Derivative("x");

Console.WriteLine(y);       // ((2 * x) + 3)
Console.WriteLine(derivative); // 2

```

SymSharp makes symbolic math easier in C#, and thus the majority of the .NET world.