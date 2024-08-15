public class Solution
{
    const int max = 20;
    List<int> current = new(max);
    List<IList<int>> result = new(max);

    public IList<IList<int>> Combine(int n, int k)
    {
        if (current.Count == k)
        {
            result.Add([..current]);
            return result;
        }        
        
        while (n > 0)
        {
            current.Add(n);
            Combine(--n, k);
            current.RemoveAt(current.Count - 1);
        }

        return result;
    }
}