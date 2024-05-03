public class Solution
{
    public int CalPoints(string[] operations)
    {
        var stack = new List<int>();

        foreach (var operation in operations)
        {
            switch (operation)
            {
                case "+":
                    stack.Add(stack[^1] + stack[^2]);
                    break;

                case "D":
                    stack.Add(stack[^1] * 2);
                    break;

                case "C":
                    stack.RemoveAt(stack.Count - 1);
                    break;

                default:
                    stack.Add(int.Parse(operation));
                    break;
            }
        }

        return stack.Sum();      
    }
}