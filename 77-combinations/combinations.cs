public class Solution
{
    static Stack<int> current = new();

    static List<IList<int>> result = new();

    public Solution()
    {
        current.Clear();
        result.Clear();
    }

    public IList<IList<int>> Combine(int n, int k)
    {
        if (current.Count == k)
        {
            result.Add([..current]);
            return result;
        }

        while (n > 0)
        {
            current.Push(n);
            Combine(--n, k);
            current.Pop();
        }

        return result;
    }
}