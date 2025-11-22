namespace SymSharp;

public class Scalar : IScalar
{
    private readonly double value;
    public Scalar(double v)
    {
        value = v;
    }

    public double Value => value;

    public double ToDouble()
    {
        return Value;
    }

    public override string ToString()
    {
        return value.ToString();
    }

    public IMathExpression Simplified()
    {
        return this;
    }
    public IMathExpression Derivative(string varname)
    {
        return new Scalar(0);
    }
}