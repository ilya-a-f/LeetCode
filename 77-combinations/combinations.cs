public class Solution
{
    List<int> current = new();
    List<IList<int>> result = new();

    public IList<IList<int>> Combine(int n, int k)
    {
        if (current.Count == k)
            result.Add([..current]);

        while (n > 0 && current.Count < k)
        {
            current.Add(n);
            Combine(--n, k);
            current.RemoveAt(current.Count - 1);
        }

        return result;
    }
}