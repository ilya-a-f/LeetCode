public class Solution
{
    public int CalPoints(string[] operations)
    {
        var result = 0;
        var stack = new List<int>();

        foreach (var operation in operations)
        {
            switch (operation)
            {
                case "D":
                    stack.Add(stack[^1] * 2);
                    result += stack[^1];
                    break;

                case "+":
                    stack.Add(stack[^1] + stack[^2]);
                    result += stack[^1];
                    break;

                case "C":
                    result -= stack[^1];
                    stack.RemoveAt(stack.Count - 1);
                    break;

                default:
                    stack.Add(int.Parse(operation));
                    result += stack[^1];
                    break;
            }
        }

        return result;
    }
}