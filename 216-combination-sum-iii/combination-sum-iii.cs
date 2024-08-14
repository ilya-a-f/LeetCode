public class Solution
{
    public IList<IList<int>> CombinationSum3(int k, int n)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        Search(0, n);
        return result;

        void Search(int i, int n)
        {
            if (current.Count == k && n == 0)
                result.Add([..current]);

            if (current.Count == k || n == 0 || i == 9)
                return;

            for (var j = i + 1; j < 10; j++)
            {
                current.Add(j);
                Search(j, n - j);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}