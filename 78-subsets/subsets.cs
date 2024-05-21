public class Solution
{
    public IList<IList<int>> Subsets(int[] nums)
    {
        var result = new List<IList<int>>();
        result.Add([]);

        foreach (var num in nums)
        for (var i = result.Count - 1; i >= 0; i--)
            result.Add([num, ..result[i]]);

        return result;
    }
}