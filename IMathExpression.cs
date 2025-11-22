namespace SymSharp;

public interface IMathExpression
{
    public IMathExpression Simplified();
    public IMathExpression Derivative(string varname);
}