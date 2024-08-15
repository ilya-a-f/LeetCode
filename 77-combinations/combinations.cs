public class Solution
{
    public IList<IList<int>> Combine(int n, int k)
    {
        var current = new List<int>();
        var result = new List<IList<int>>();
        Search(1);
        return result;

        void Search(int i)
        {
            if (current.Count == k)
            {
                result.Add([..current]);
                return;
            }

            for (var j = i; j <= n; j++)
            {
                current.Add(j);
                Search(j + 1);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}