public class Solution
{
    public IList<IList<int>> Subsets(int[] nums)
    {
        var total = 1 << nums.Length;
        var result = new List<IList<int>>(total);
        result.Add([]);

        for (var i = 0; i < nums.Length; i++)
        for (var j = result.Count - 1; j >= 0; j--)
            result.Add([..result[j], nums[i]]);

        return result;
    }
}