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

var x = new Variable("x");
var expr = new AddOperator(new MultiplyOperator(new Scalar(2.0), x), new Scalar(3.0));
var derivative = expr.Derivative("x");

Console.WriteLine(expr);       // 2x + 3
Console.WriteLine(derivative); // 2

```

SymSharp makes symbolic math... *possible* in C#, and thus the majority of the .NET world.