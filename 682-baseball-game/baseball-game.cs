public class Solution
{
    public int CalPoints(string[] operations)
    {
        var stack = new List<int>();

        foreach (var operation in operations)
        {
            if (operation is "D")
                stack.Add(stack[^1] * 2);

            if (operation is "+")
                stack.Add(stack[^1] + stack[^2]);
            
            if (operation is "C")
                stack.RemoveAt(stack.Count - 1);

            if (int.TryParse(operation, out var x))
                stack.Add(x);
        }

        return stack.Sum();
    }
}