public class Solution
{
    public IList<IList<int>> Combine(int n, int k,
        List<IList<int>> result = null,
        List<int> current = null)
    {
        result ??= new();
        current ??= new();

        if (current.Count == k)
        {
            result.Add(current);
        }
        else if (n > 0)
        {
            Combine(n - 1, k, result, [..current]);
            Combine(n - 1, k, result, [..current, n]);
        }

        return result;
    }
}