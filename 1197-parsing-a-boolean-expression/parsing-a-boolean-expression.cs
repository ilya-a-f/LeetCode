using System.Linq.Expressions;

public class Solution
{
    readonly Expression t = Expression.Constant(true, typeof(bool));
    readonly Expression f = Expression.Constant(false, typeof(bool));

    public bool ParseBoolExpr(string expression)
    {
        var stack = new Stack<Expression>();

        for (var i = expression.Length - 1; i >= 0; i--)
        {
            switch (expression[i])
            {
                case ',': break;
                case '(': break;
                case 't': stack.Push(t); break;
                case 'f': stack.Push(f); break;
                case ')': stack.Push(null); break;

                case '&':
                    var exprAnd = t;
                    while (stack.TryPop(out var pop) && pop != null)
                        exprAnd = Expression.AndAlso(pop, exprAnd);
                    stack.Push(exprAnd);
                    break;

                case '|':
                    var exprOr = f;
                    while (stack.TryPop(out var pop) && pop != null)
                        exprOr = Expression.OrElse(pop, exprOr);
                    stack.Push(exprOr);
                    break;

                case '!':
                    var exprNot = Expression.Not(stack.Pop());
                    stack.Pop();
                    stack.Push(exprNot);
                    break;
            }
        }

        var expr = stack.Pop();
        var lambda = Expression.Lambda<Func<bool>>(expr);
        var function = lambda.Compile(false);
        return function();
    }
}