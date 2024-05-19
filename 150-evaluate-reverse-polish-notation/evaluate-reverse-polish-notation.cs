public class Solution
{
    static Dictionary<string, Func<int, int, int>> operators = new()
    {
        ["+"] = (op1, op2) => op2 + op1,
        ["-"] = (op1, op2) => op2 - op1,
        ["*"] = (op1, op2) => op2 * op1,
        ["/"] = (op1, op2) => op2 / op1,
    };

    public int EvalRPN(string[] tokens) => tokens.Aggregate(
        seed: new Stack<int>(),
        func: (stack, token) =>
        {
            if (operators.TryGetValue(token, out var func))
                stack.Push(func(stack.Pop(), stack.Pop()));

            if (int.TryParse(token, out var num))
                stack.Push(num);

            return stack;
        },
        resultSelector: stack => stack.Pop());
}