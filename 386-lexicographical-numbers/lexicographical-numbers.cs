public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>(n);
        var size = (int)Math.Log10(n) + 1;
        Span<int> stack = stackalloc int[size + 1];
        var index = 0;
        Push(stack, 1);

        while (TryPop(stack) is var val && val > 0)
        {
            if (val <= n)
            {
                result.Add(val);

                if (val % 10 != 9)
                    Push(stack, val + 1);

                Push(stack, val * 10);
            }
        }

        return result;

        void Push(Span<int> stack, int val) => stack[index++] = val;

        int TryPop(Span<int> stack) => index > 0 ? stack[--index] : 0;
    }
}