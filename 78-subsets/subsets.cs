public class Solution
{
    public IList<IList<int>> Subsets(int[] nums)
    {
        var result = new List<IList<int>>();
        result.Add(new List<int>());

        foreach (var num in nums)
        {
            foreach (var res in result.ToList())
            {
                result.Add([..res, num]);
            }
        }

        return result;
    }
}