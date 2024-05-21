public class Solution
{
    public IList<IList<int>> Subsets(int[] nums)
    {
        var total = 1 << nums.Length;
        var result = new List<IList<int>>(total);
        result.Add([]);

        for (var i = nums.Length - 1; i >= 0; i--)
        for (var j = result.Count - 1; j >= 0; j--)
            result.Add([..result[j], nums[i]]);

        return result;
    }
}