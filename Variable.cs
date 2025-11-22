namespace SymSharp;

public class Variable(string theName) : IMathExpression
{
    private readonly string name = theName;

    public string Name => name;

    public override string ToString()
    {
        return Name;
    }

    public IMathExpression Simplified() { return this; }
    public IMathExpression Derivative(string varname) { return varname == Name ? new Scalar(1) : new Scalar(0); }
}