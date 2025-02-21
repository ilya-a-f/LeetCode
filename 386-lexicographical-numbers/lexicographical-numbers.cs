public class Solution
{
    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>(n);
        const int MaxSize = 6;
        Span<int> stack = stackalloc int[MaxSize];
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