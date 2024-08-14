public class Solution
{
    const int Start  = 1;
    const int Finish = 9;

    public IList<IList<int>> CombinationSum3(int k, int n)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        Search(Start, n);
        return result;

        void Search(int i, int n)
        {
            if (current.Count == k && n == 0)
                result.Add([..current]);

            if (current.Count == k || n <= 0)
                return;

            for (var j = i; j <= Finish && j <= n; j++)
            {
                current.Add(j);
                Search(j + 1, n - j);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}