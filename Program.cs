using SymSharp;

var x = new Variable("x");
var y = new MultiplyOperator(x, x);
Console.WriteLine("y = x^2");
Console.WriteLine($"dy/dx = {y.Derivative("x")}");