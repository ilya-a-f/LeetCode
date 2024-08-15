public class Solution
{
    public IList<IList<int>> Combine(int n, int k,
        List<IList<int>> result = null,
        Stack<int> current = null)
    {
        result ??= new();
        current ??= new();

        if (current.Count == k)
        {
            result.Add([..current]);
        }
        else if (n > 0)
        {
            current.Push(n);
            Combine(n - 1, k, result, current);
            current.Pop();
            Combine(n - 1, k, result, current);
        }

        return result;
    }
}