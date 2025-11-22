namespace SymSharp;

public class SubtractOperator : IBinaryOperator
{
    private readonly IMathExpression left;
    private readonly IMathExpression right;

    public IMathExpression Left => left;
    public IMathExpression Right => right;

    public SubtractOperator(IMathExpression left, IMathExpression right)
    {
        this.left = left;
        this.right = right;
    }

    public override string ToString()
    {
        return $"{Left} - {Right}";
    }

    public IMathExpression Simplified()
    {
        IMathExpression simplifiedLeft = Left.Simplified();
        IMathExpression simplifiedRight = Right.Simplified();

        // Case: both scalars → collapse into one scalar
        if (simplifiedLeft is Scalar leftScalar && simplifiedRight is Scalar rightScalar)
        {
            return new Scalar(leftScalar.ToDouble() - rightScalar.ToDouble());
        }

        // Case: x - 0 → x
        if (simplifiedRight is Scalar zeroRight && zeroRight.ToDouble() == 0.0)
        {
            return simplifiedLeft;
        }

        // Case: 0 - x → -x
        if (simplifiedLeft is Scalar zeroLeft && zeroLeft.ToDouble() == 0.0)
        {
            return new MultiplyOperator(new Scalar(-1), simplifiedRight).Simplified();
        }

        // Case: x - x → 0
        if (simplifiedLeft.ToString() == simplifiedRight.ToString())
        {
            return new Scalar(0);
        }

        // Case: (a * x) - (b * x) → (a-b) * x
        if (simplifiedLeft is MultiplyOperator ml && simplifiedRight is MultiplyOperator mr)
        {
            if (ml.Left is Scalar sl && mr.Left is Scalar sr &&
                ml.Right.ToString() == mr.Right.ToString())
            {
                return new MultiplyOperator(new Scalar(sl.ToDouble() - sr.ToDouble()), ml.Right).Simplified();
            }
            if (ml.Right is Scalar slr && mr.Right is Scalar srr &&
                ml.Left.ToString() == mr.Left.ToString())
            {
                return new MultiplyOperator(new Scalar(slr.ToDouble() - srr.ToDouble()), ml.Left).Simplified();
            }
        }

        // Case: (a * x) - x → (a-1) * x
        if (simplifiedLeft is MultiplyOperator ml2 && simplifiedRight is Variable vr &&
            ml2.Right.ToString() == vr.ToString() && ml2.Left is Scalar sl2)
        {
            return new MultiplyOperator(new Scalar(sl2.ToDouble() - 1), vr).Simplified();
        }
        if (simplifiedRight is MultiplyOperator mr2 && simplifiedLeft is Variable vl &&
            mr2.Right.ToString() == vl.ToString() && mr2.Left is Scalar sr2)
        {
            return new MultiplyOperator(new Scalar(1 - sr2.ToDouble()), vl).Simplified();
        }

        // Case: reorder Scalar - Variable → Variable - Scalar (optional consistency)
        if (simplifiedLeft is Scalar && simplifiedRight is Variable)
        {
            return new SubtractOperator(simplifiedRight, simplifiedLeft);
        }

        // Default: keep as is
        return new SubtractOperator(simplifiedLeft, simplifiedRight);
    }

    public IMathExpression Derivative(string varname)
    {
        return new SubtractOperator(Left.Derivative(varname), Right.Derivative(varname)).Simplified();
    }
}
