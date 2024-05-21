public class Solution
{
    public IList<IList<int>> Subsets(int[] nums)
    {
        var result = new List<IList<int>>();

        for (var i = 0; i < (1 << nums.Length); i++)
        {
            result.Add(new List<int>());

            for (var j = 0; j < nums.Length; j++)
                if ((i & (1 << j)) != 0)
                    result[^1].Add(nums[j]);
        }

        return result;
    }
}