namespace SymSharp;


/// <summary>
/// Represents a numeric scalar value in the expression tree.
/// Extends <see cref="IMathExpression"/> with conversion helpers.
/// </summary>
public interface IScalar : IMathExpression
{
    /// <summary>
    /// Converts the scalar to a double precision value.
    /// </summary>
    public double ToDouble();

    /// <summary>
    /// Returns the string representation of the scalar.
    /// Implementations typically override <see cref="object.ToString"/>.
    /// </summary>
    public string ToString();
}