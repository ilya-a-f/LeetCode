public class Solution
{
    private Stack<int> current = new();

    private List<IList<int>> result = new();

    public IList<IList<int>> Combine(int n, int k)
    {
        if (current.Count == k)
        {
            result.Add(current.ToArray());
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