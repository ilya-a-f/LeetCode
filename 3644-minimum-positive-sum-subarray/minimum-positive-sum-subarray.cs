public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var result = int.MaxValue;
        var prefix = new List<int>([0]);
        prefix.EnsureCapacity(nums.Count);
        foreach (var num in nums)
            prefix.Add(prefix[^1] + num);

        for (var i = 0; i < prefix.Count; i++)
        for (var j = l; i + j < prefix.Count; j++)
        {
            if (j > r)
                break;

            var sum = prefix[i + j] - prefix[i];
            if (result > sum && sum > 0)
                result = sum;
        }

        return result != int.MaxValue ? result : -1;
    }
}