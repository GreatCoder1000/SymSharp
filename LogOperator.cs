namespace SymSharp;

public class LogOperator : IUnaryOperator
{
    private readonly IMathExpression inner;

    public IMathExpression Inner => inner;

    public LogOperator(IMathExpression inner)
    {
        this.inner = inner;
    }

    public override string ToString()
    {
        return $"ln({Inner})";
    }

    public IMathExpression Simplified()
    {
        IMathExpression simplifiedInner = Inner.Simplified();

        // Case: ln(constant) → evaluate directly
        if (simplifiedInner is Scalar s)
        {
            return new Scalar(Math.Log(s.ToDouble()));
        }

        // Default: keep symbolic
        return new LogOperator(simplifiedInner);
    }

    public IMathExpression Derivative(string varname)
    {
        // d/dx ln(f(x)) = f'(x) / f(x)
        return new DivideOperator(Inner.Derivative(varname), Inner).Simplified();
    }
}