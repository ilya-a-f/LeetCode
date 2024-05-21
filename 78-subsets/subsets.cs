public class Solution
{
    public IList<IList<int>> Subsets(int[] nums)
    {
        var result = new List<IList<int>>(1 << nums.Length);
        result.Add([]);

        for (var i = 0; i < nums.Length; i++)
        for (var j = result.Count - 1; j >= 0; j--)
            result.Add([..result[j], nums[i]]);

        return result;
    }
}