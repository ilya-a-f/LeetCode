public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var sum = 0;
        var prefix = new List<int>(nums.Count);
        foreach (var num in nums)
            prefix.Add(sum += num);

        var result = int.MaxValue;

        for (var i = 0; i < prefix.Count; i++)
        for (var j = i + l - 1; j < i + r && j < prefix.Count; j++)
        {
            var subSum = prefix[j] - prefix[i] + nums[i];
            if (result > subSum && subSum > 0)
                result = subSum;
        }

        return result != int.MaxValue ? result : -1;
    }
}