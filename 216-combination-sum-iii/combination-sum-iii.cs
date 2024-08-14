public class Solution
{
    public IList<IList<int>> CombinationSum3(int k, int n)
    {
        var result = new List<IList<int>>();
        var current = new List<int>();
        Search(1, n);
        return result;

        void Search(int i, int n)
        {
            if (current.Count == k && n == 0)
                result.Add([..current]);
            
            if (i < 10 && current.Count < k && n > 0)
            {
                current.Add(i);
                Search(i + 1, n - i);
                current.RemoveAt(current.Count - 1);
                Search(i + 1, n);
            }
        }        
    }
}