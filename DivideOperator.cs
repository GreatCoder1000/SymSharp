namespace SymSharp;

public class DivideOperator : IBinaryOperator
{
    private readonly IMathExpression left;
    private readonly IMathExpression right;

    public IMathExpression Left => left;
    public IMathExpression Right => right;

    public DivideOperator(IMathExpression left, IMathExpression right)
    {
        this.left = left;
        this.right = right;
    }

    public override string ToString()
    {
        return $"{Left} / {Right}";
    }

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
