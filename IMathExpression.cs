namespace SymSharp;


/// <summary>
/// Represents a symbolic mathematical expression which can be simplified
/// and differentiated with respect to a variable.
/// </summary>
public interface IMathExpression
{
    /// <summary>
    /// Returns a simplified form of this expression.
    /// Implementations should try to collapse constants and apply simplification rules.
    /// </summary>
    public IMathExpression Simplified();

    /// <summary>
    /// Computes the derivative of this expression with respect to the given variable name.
    /// </summary>
    /// <param name="varname">The variable name to differentiate with respect to.</param>
    /// <returns>The derivative expression.</returns>
    public IMathExpression Derivative(string varname);
}