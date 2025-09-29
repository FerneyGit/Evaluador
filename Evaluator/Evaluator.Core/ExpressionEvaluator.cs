using System.Globalization;

namespace Evaluator.Core;

public class ExpressionEvaluator
{
    public static double Evaluate(string infix)
    {
        var postfix = InfixToPostfix(infix);
        return Calulate(postfix);
    }

    private static string InfixToPostfix(string infix)
    {
        var stack = new Stack<char>();
        var postfixBuilder = new System.Text.StringBuilder();

        int i = 0;
        int n = infix.Length;

        bool IsOp(char c) => IsOperator(c);

        while (i < n)
        {
            char c = infix[i];

            if (char.IsWhiteSpace(c))
            {
                i++;
                continue;
            }

            if (char.IsDigit(c) || c == '.')
            {
                int j = i;
                while (j < n && (char.IsDigit(infix[j]) || infix[j] == '.')) j++;
                var number = infix.Substring(i, j - i);
                if (postfixBuilder.Length > 0) postfixBuilder.Append(' ');
                postfixBuilder.Append(number);
                i = j;
                continue;
            }

            if (IsOp(c))
            {
                if (c == ')')
                {
                    while (stack.Count > 0 && stack.Peek() != '(')
                    {
                        postfixBuilder.Append(' ');
                        postfixBuilder.Append(stack.Pop());
                    }
                    if (stack.Count > 0 && stack.Peek() == '(') stack.Pop();
                }
                else if (c == '(')
                {
                    stack.Push(c);
                }
                else
                {
                    while (stack.Count > 0 && IsOp(stack.Peek()) &&
                           ((PriorityStack(stack.Peek()) > PriorityStack(c)) ||
                            (PriorityStack(stack.Peek()) == PriorityStack(c) && c != '^')))
                    {
                        postfixBuilder.Append(' ');
                        postfixBuilder.Append(stack.Pop());
                    }
                    stack.Push(c);
                }
            }

            i++;
        }

        while (stack.Count > 0)
        {
            postfixBuilder.Append(' ');
            postfixBuilder.Append(stack.Pop());
        }

        return postfixBuilder.ToString().Trim();
    }

    private static bool IsOperator(char item) => item is '^' or '/' or '*' or '%' or '+' or '-' or '(' or ')';

    private static int PriorityInfix(char op) => op switch
    {
        '^' => 4,
        '*' or '/' or '%' => 2,
        '-' or '+' => 1,
        '(' => 5,
        _ => throw new Exception("Invalid expression."),
    };

    private static int PriorityStack(char op) => op switch
    {
        '^' => 3,
        '*' or '/' or '%' => 2,
        '-' or '+' => 1,
        '(' => 0,
        _ => throw new Exception("Invalid expression."),
    };

    private static double Calulate(string postfix)
    {
        var stack = new Stack<double>();
        var tokens = postfix.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        foreach (var token in tokens)
        {
            if (token.Length == 1 && IsOperator(token[0]))
            {
                var op2 = stack.Pop();
                var op1 = stack.Pop();
                stack.Push(Calulate(op1, token[0], op2));
            }
            else
            {
                stack.Push(double.Parse(token, CultureInfo.InvariantCulture));
            }
        }
        return stack.Peek();
    }

    private static double Calulate(double op1, char item, double op2) => item switch
    {
        '*' => op1 * op2,
        '/' => op1 / op2,
        '^' => Math.Pow(op1, op2),
        '+' => op1 + op2,
        '-' => op1 - op2,
        _ => throw new Exception("Invalid expression."),
    };
}