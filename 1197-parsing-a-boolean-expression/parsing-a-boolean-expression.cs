using System.Linq.Expressions;

public class Solution
{
    Expression t = Expression.Constant(true,  typeof(bool));
    Expression f = Expression.Constant(false, typeof(bool));

    public bool ParseBoolExpr(string expression)
    {
        var stack = new Stack<Expression>();

        for (var i = 1; i <= expression.Length; i++)
        {
            switch (expression[^i])
            {
                case ',': break;
                case '(': break;
                case 't': stack.Push(t); break;
                case 'f': stack.Push(f); break;
                case ')': stack.Push(null); break;

                case '&':
                    var exprAnd = t;
                    while (stack.TryPop(out var pop) && pop != null)
                        exprAnd = Expression.AndAlso(exprAnd, pop);
                    stack.Push(exprAnd);
                    break;

                case '|':
                    var exprOr = f;
                    while (stack.TryPop(out var pop) && pop != null)
                        exprOr = Expression.OrElse(exprOr, pop);
                    stack.Push(exprOr);
                    break;

                case '!':
                    var exprNot = f;
                    while (stack.TryPop(out var pop) && pop != null)
                        exprNot = Expression.Not(pop);
                    stack.Push(exprNot);
                    break;
            }
        }

        var expr = stack.Pop();
        var lambda = Expression.Lambda<Func<bool>>(expr);
        var function = lambda.Compile();
        return function();
    }
}