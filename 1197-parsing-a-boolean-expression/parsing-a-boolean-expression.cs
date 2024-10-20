public class Solution
{
    public bool ParseBoolExpr(string expression)
    {
        var stack = new Stack<bool?>();

        for (var i = 1; i <= expression.Length; i++)
        {
            switch (expression[^i])
            {
                case ',': break;
                case '(': break;
                case 't': stack.Push(true); break;
                case 'f': stack.Push(false); break;
                case ')': stack.Push(null); break;

                case '&':
                    var and = true;
                    while (stack.TryPop(out var pop) && pop != null)
                        and &= pop.Value;
                    stack.Push(and);
                    break;

                case '|':
                    var or = false;
                    while (stack.TryPop(out var pop) && pop != null)
                        or |= pop.Value;
                    stack.Push(or);
                    break;

                case '!':
                    var not = false;
                    while (stack.TryPop(out var pop) && pop != null)
                        not = !pop.Value;
                    stack.Push(not);
                    break;
            }
        }

        return stack.Pop().Value;
    }
}