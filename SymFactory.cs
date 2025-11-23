using System;
using System.Collections.Generic;
using System.Globalization;

namespace SymSharp;

public static class SymFactory
{
    public static IMathExpression FromString(string expr)
    {
        var tokens = Tokenize(expr);
        var output = new Stack<IMathExpression>();
        var ops = new Stack<string>();

        foreach (var token in tokens)
        {
            if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out var num))
            {
                output.Push(new Scalar(num));
            }
            else if (IsVariable(token))
            {
                output.Push(new Variable(token));
            }
            else if (IsFunction(token))
            {
                ops.Push(token);
            }
            else if (IsOperator(token))
            {
                while (ops.Count > 0 && Precedence(ops.Peek()) >= Precedence(token))
                {
                    PopOperator(output, ops.Pop());
                }
                ops.Push(token);
            }
            else if (token == "(")
            {
                ops.Push(token);
            }
            else if (token == ")")
            {
                while (ops.Count > 0 && ops.Peek() != "(")
                    PopOperator(output, ops.Pop());
                ops.Pop(); // remove "("
                if (ops.Count > 0 && IsFunction(ops.Peek()))
                    PopOperator(output, ops.Pop());
            }
        }

        while (ops.Count > 0)
            PopOperator(output, ops.Pop());

        return output.Pop();
    }

    // --- Helpers ---

    private static List<string> Tokenize(string expr)
    {
        // Build raw tokens but split when char category changes between digit and letter.
        var tokens = new List<string>();
        var current = new System.Text.StringBuilder();
        // category: 1 = digit/period, 2 = letter, 3 = other (operators/paren)
        static int cat(char c) => char.IsWhiteSpace(c) ? 0
            : (char.IsDigit(c) || c == '.') ? 1
            : (char.IsLetter(c) ? 2 : 3);

        int prevCat = -1;
        foreach (var c in expr)
        {
            if (char.IsWhiteSpace(c)) continue;
            int curCat = cat(c);
            if (prevCat == -1)
            {
                // start first token
                if (curCat == 3)
                    tokens.Add(c.ToString());
                else
                    current.Append(c);
            }
            else if (curCat == prevCat && curCat != 3)
            {
                // continue same-word token (numbers or letters)
                current.Append(c);
            }
            else
            {
                // flush current token if any
                if (current.Length > 0)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                }
                // operators/paren are single-character tokens
                if (curCat == 3)
                    tokens.Add(c.ToString());
                else
                    current.Append(c);
            }
            prevCat = curCat;
        }
        if (current.Length > 0) tokens.Add(current.ToString());

        // Insert implicit multiplication tokens where appropriate.
        var expanded = new List<string>();
        string? last = null;
        foreach (var t in tokens)
        {
            if (last != null)
            {
                bool lastIsNumber = char.IsDigit(last[0]) || last[0] == '.';
                bool lastIsVariable = char.IsLetter(last[0]);
                bool lastIsCloseParen = last == ")";
                bool curIsNumber = char.IsDigit(t[0]) || t[0] == '.';
                bool curIsVariable = char.IsLetter(t[0]);
                bool curIsOpenParen = t == "(";

                // pattern: (number|variable|')') followed by (variable|number|'(') => implicit multiplication
                if ((lastIsNumber || lastIsVariable || lastIsCloseParen) &&
                    (curIsVariable || curIsNumber || curIsOpenParen))
                {
                    expanded.Add("*");
                }
            }
            expanded.Add(t);
            last = t;
        }
        return expanded;
    }

    private static bool IsVariable(string token) => char.IsLetter(token[0]) && !IsFunction(token);
    private static bool IsFunction(string token) => token == "log" || token == "sin" || token == "cos";
    private static bool IsOperator(string token) => "+-*/^".Contains(token);

    private static int Precedence(string op) => op switch
    {
        "+" or "-" => 1,
        "*" or "/" => 2,
        "^" => 3,
        _ => 0
    };

    private static void PopOperator(Stack<IMathExpression> output, string op)
    {
        if (IsFunction(op))
        {
            var arg = output.Pop();
            if (op == "log") output.Push(new LogOperator(arg));
            // extend with SinOperator, CosOperator, etc.
        }
        else
        {
            var right = output.Pop();
            var left = output.Pop();
            output.Push(op switch
            {
                "+" => new AddOperator(left, right),
                "-" => new SubtractOperator(left, right),
                "*" => new MultiplyOperator(left, right),
                "/" => new DivideOperator(left, right),
                "^" => new PowerOperator(left, right),
                _ => throw new InvalidOperationException($"Unknown operator {op}")
            });
        }
    }
}