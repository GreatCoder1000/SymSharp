namespace SymSharp;

/// <summary>
/// Represents binary multiplication between two expressions.
/// </summary>
public class MultiplyOperator : IBinaryOperator
{
    /// <summary>
    /// The left operand.
    /// </summary>
    private readonly IMathExpression left;

    /// <summary>
    /// The right operand.
    /// </summary>
    private readonly IMathExpression right;

    /// <summary>
    /// Gets the left operand.
    /// </summary>
    public IMathExpression Left => left;

    /// <summary>
    /// Gets the right operand.
    /// </summary>
    public IMathExpression Right => right;

    /// <summary>
    /// Constructs a multiplication operator with the specified operands.
    /// </summary>
    /// <param name="left">Left operand.</param>
    /// <param name="right">Right operand.</param>
    public MultiplyOperator(IMathExpression left, IMathExpression right)
    {
        this.left = left;
        this.right = right;
    }

    /// <summary>
    /// Returns a textual representation of the multiplication.
    /// </summary>
    public override string ToString()
    {
        return $"({Left} * {Right})";
    }

    /// <summary>
    /// Simplifies the multiplication expression by applying algebraic and constant-folding rules.
    /// </summary>
    public IMathExpression Simplified()
    {
        IMathExpression simplifiedLeft = Left.Simplified();
        IMathExpression simplifiedRight = Right.Simplified();
        IMathExpression combinedExpression = new MultiplyOperator(simplifiedLeft, simplifiedRight);

        // Case: both scalars → collapse into one scalar
        if (simplifiedLeft is Scalar leftScalar && simplifiedRight is Scalar rightScalar)
        {
            double leftValue = leftScalar.ToDouble();
            double rightValue = rightScalar.ToDouble();
            double product = leftValue * rightValue;

            if (double.IsFinite(leftValue) && double.IsFinite(rightValue) && !double.IsFinite(product))
            {
                return combinedExpression;
            }

            return new Scalar(product);
        }

        // Case: x * 1 → x
        if (simplifiedRight is Scalar oneRight && oneRight.ToDouble() == 1.0)
        {
            return simplifiedLeft;
        }

        // Case: 1 * x → x
        if (simplifiedLeft is Scalar oneLeft && oneLeft.ToDouble() == 1.0)
        {
            return simplifiedRight;
        }

        // Case: x * 0 → 0
        if (simplifiedRight is Scalar zeroRight && zeroRight.ToDouble() == 0.0)
        {
            return new Scalar(0);
        }

        // Case: 0 * x → 0
        if (simplifiedLeft is Scalar zeroLeft && zeroLeft.ToDouble() == 0.0)
        {
            return new Scalar(0);
        }

        // Case: reorder Variable * Scalar → Scalar * Variable
        if (simplifiedLeft is Variable && simplifiedRight is Scalar)
        {
            return new MultiplyOperator(simplifiedRight, simplifiedLeft);
        }

        return combinedExpression;
    }

    /// <summary>
    /// Applies the product rule for derivatives: (uv)' = u'v + uv'.
    /// </summary>
    /// <param name="varname">The variable name to differentiate with respect to.</param>
    public IMathExpression Derivative(string varname)
    {
        // Product rule: (uv)' = u'v + uv'
        return new AddOperator(
            new MultiplyOperator(Right, Left.Derivative(varname)),
            new MultiplyOperator(Left, Right.Derivative(varname))
        ).Simplified();
    }
}
