public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>();
        var stack = new Stack<int>([1]);

        while (stack.TryPop(out var val))
        {
            if (val <= n)
            {
                result.Add(val);

                if (val % 10 != 9)
                    stack.Push(val + 1);

                stack.Push(val * 10);
            }
        }

        return result;
    }
}