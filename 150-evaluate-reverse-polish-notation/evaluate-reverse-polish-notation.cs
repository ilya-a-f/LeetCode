public class Solution
{
    static Dictionary<string, Func<int, int, int>> operators = new()
    {
        ["+"] = (op1, op2) => op1 + op2,
        ["-"] = (op1, op2) => op1 - op2,
        ["*"] = (op1, op2) => op1 * op2,
        ["/"] = (op1, op2) => op1 / op2,
    };

    public int EvalRPN(string[] tokens)
    {
        var stack = new Stack<int>();

        foreach (var token in tokens)
        {
            switch (token)
            {
                case var opr when operators.ContainsKey(opr):
                    var fun = operators[opr];
                    var op2 = stack.Pop();
                    var op1 = stack.Pop();
                    var res = fun(op1, op2);
                    stack.Push(res);
                    break;

                default:
                    var num = int.Parse(token);
                    stack.Push(num);
                    break;
            }
        }

        return stack.Pop();
    }
}