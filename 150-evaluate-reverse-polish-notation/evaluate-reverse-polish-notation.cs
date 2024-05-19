public class Solution
{
    public int EvalRPN(string[] tokens)
    {
        var stack = new Stack<int>();

        foreach (var token in tokens)
        {
            switch (token)
            {
                case "+":
                {
                    var op1 = stack.Pop();
                    var op2 = stack.Pop();
                    stack.Push(op1 + op2);
                    break;
                }

                case "-":
                {
                    var op1 = stack.Pop();
                    var op2 = stack.Pop();
                    stack.Push(op2 - op1);
                    break;
                }

                case "*":
                {
                    var op1 = stack.Pop();
                    var op2 = stack.Pop();
                    stack.Push(op1 * op2);
                    break;
                }

                case "/":
                {
                    var op1 = stack.Pop();
                    var op2 = stack.Pop();
                    stack.Push(op2 / op1);
                    break;
                }

                default:
                {
                    var value = int.Parse(token);
                    stack.Push(value);
                    break;
                }
            }
        }

        return stack.Pop();
    }
}