public class Solution
{
    const int MaxSize = 6;

    public IList<int> LexicalOrder(int n)
    {
        var result = new List<int>(n);
        var stack = new int[MaxSize];
        var index = 0;
        Push(1);

        while (TryPop() is var val && val > 0)
        {
            if (val <= n)
            {
                result.Add(val);

                if (val % 10 != 9)
                    Push(val + 1);

                Push(val * 10);
            }
        }

        return result;

        void Push(int val) => stack[index++] = val;

        int TryPop() => index > 0 ? stack[--index] : 0;
    }
}