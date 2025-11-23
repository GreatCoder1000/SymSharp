namespace SymSharp;

public sealed class Scalar : IScalar
{
    public double Value { get; }

    public Scalar(double value) => Value = value;
    public double ToDouble() => Value;

    // Implicit conversion from double → Scalar
    public static implicit operator Scalar(double value) => new Scalar(value);

    public override string ToString() => Value.ToString();

    public IMathExpression Derivative(string varname) => new Scalar(0);

    public IMathExpression Simplified() => this;
}
