namespace SymSharp;

public interface IScalar : IMathExpression
{
    public double ToDouble();
    public string ToString();
}