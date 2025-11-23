namespace SymSharp;

/// <summary>
/// Represents binary division between two expressions (left / right).
/// </summary>
public class DivideOperator : IBinaryOperator
{
    /// <summary>
    /// The left operand (numerator).
    /// </summary>
    private readonly IMathExpression left;

    /// <summary>
    /// The right operand (denominator).
    /// </summary>
    private readonly IMathExpression right;

    /// <summary>
    /// Gets the numerator expression.
    /// </summary>
    public IMathExpression Left => left;

    /// <summary>
    /// Gets the denominator expression.
    /// </summary>
    public IMathExpression Right => right;

    /// <summary>
    /// Constructs a division operator with the specified numerator and denominator.
    /// </summary>
    /// <param name="left">Numerator.</param>
    /// <param name="right">Denominator.</param>
    public DivideOperator(IMathExpression left, IMathExpression right)
    {
        this.left = left;
        this.right = right;
    }

    /// <summary>
    /// Returns a textual representation of the division.
    /// </summary>
    public override string ToString()
    {
        return $"({Left} / {Right})";
    }

    /// <summary>
    /// Simplifies the division expression by applying algebraic and constant-folding rules.
    /// </summary>
    public IMathExpression Simplified()
    {
        IMathExpression simplifiedLeft = Left.Simplified();
        IMathExpression simplifiedRight = Right.Simplified();

        // Case: both scalars → collapse into one scalar
        if (simplifiedLeft is Scalar l && simplifiedRight is Scalar r)
        {
            return new Scalar(l.ToDouble() / r.ToDouble());
        }

        // Case: 0 / x → 0
        if (simplifiedLeft is Scalar zeroLeft && zeroLeft.ToDouble() == 0.0)
        {
            return new Scalar(0);
        }

        // Case: x / 1 → x
        if (simplifiedRight is Scalar oneRight && oneRight.ToDouble() == 1.0)
        {
            return simplifiedLeft;
        }

        // Case: x / x → 1
        if (simplifiedLeft.ToString() == simplifiedRight.ToString())
        {
            return new Scalar(1);
        }

        return new DivideOperator(simplifiedLeft, simplifiedRight);
    }

    /// <summary>
    /// Computes derivative using the quotient rule: (f/g)' = (f' g - f g') / g^2.
    /// </summary>
    /// <param name="varname">The variable name to differentiate with respect to.</param>
    public IMathExpression Derivative(string varname)
    {
        // Quotient rule: (f/g)' = (f' g - f g') / g^2
        return new DivideOperator(
          new SubtractOperator(
            new MultiplyOperator(Left.Derivative(varname), Right),
            new MultiplyOperator(Left, Right.Derivative(varname))
          ).Simplified(),
          new PowerOperator(Right, new Scalar(2)).Simplified()
        ).Simplified();
    }
}
