namespace SymSharp;

/// <summary>
/// A numeric scalar expression (wrapper around a double).
/// </summary>
public class Scalar : IScalar
{
    /// <summary>
    /// The underlying double value.
    /// </summary>
    private readonly double value;

    /// <summary>
    /// Creates a new scalar with the given value.
    /// </summary>
    /// <param name="v">The numeric value.</param>
    public Scalar(double v)
    {
        value = v;
    }

    /// <summary>
    /// Gets the scalar value.
    /// </summary>
    public double Value => value;

    /// <summary>
    /// Returns the scalar as a double.
    /// </summary>
    public double ToDouble()
    {
        return Value;
    }

    /// <summary>
    /// Returns the string representation of the scalar.
    /// </summary>
    public override string ToString()
    {
        return value.ToString();
    }

    /// <summary>
    /// A scalar is already simplified; returns itself.
    /// </summary>
    public IMathExpression Simplified()
    {
        return this;
    }

    /// <summary>
    /// The derivative of a constant scalar is zero.
    /// </summary>
    /// <param name="varname">Ignored.</param>
    /// <returns>A scalar zero.</returns>
    public IMathExpression Derivative(string varname)
    {
        return new Scalar(0);
    }
}