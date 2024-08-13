public class Solution
{
    public IList<IList<int>> CombinationSum(int[] candidates, int target)
    {
        Array.Sort(candidates);
        var result = new List<IList<int>>();
        Search(0, target, new());
        return result;

        void Search(int i, int target, List<int> current)
        {
            if (target == 0)
            {
                result.Add([..current]);
            }
            else if (target > 0 && i < candidates.Length)
            {
                current.Add(candidates[i]);
                Search(i, target - candidates[i], current);
                current.RemoveAt(current.Count - 1);
                Search(i + 1, target, current);
            }
        }
    }
}