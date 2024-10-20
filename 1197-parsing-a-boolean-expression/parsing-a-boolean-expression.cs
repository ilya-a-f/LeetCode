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
                    var and = t;
                    while (stack.TryPop(out var pop) && pop != null)
                        and = Expression.AndAlso(and, pop);
                    stack.Push(and);
                    break;

                case '|':
                    var or = f;
                    while (stack.TryPop(out var pop) && pop != null)
                        or = Expression.OrElse(or, pop);
                    stack.Push(or);
                    break;

                case '!':
                    var not = f;
                    while (stack.TryPop(out var pop) && pop != null)
                        not = Expression.Not(pop);
                    stack.Push(not);
                    break;
            }
        }

        var expr = stack.Pop();
        var lambda = Expression.Lambda<Func<bool>>(expr);
        var function = lambda.Compile();
        return function();
    }
}