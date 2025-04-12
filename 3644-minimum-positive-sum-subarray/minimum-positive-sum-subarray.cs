public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var result = int.MaxValue;
        var prefix = new int[nums.Count + 1];

        for (var i = 0; i < nums.Count; i++)
            prefix[i + 1] = prefix[i] + nums[i];

        for (var i = 0; i < prefix.Length; i++)
        for (var size = l; size <= r && i + size < prefix.Length; size++)
        {
            var sum = prefix[i + size] - prefix[i];
            if (result > sum && sum > 0)
                result = sum;
        }

        return result != int.MaxValue ? result : -1;
    }
}