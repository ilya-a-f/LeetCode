public class Solution
{
    public int MinimumSumSubarray(IList<int> nums, int l, int r)
    {
        var sum = 0;
        var prefix = nums.Select(num => sum += num).ToArray();
        var result = int.MaxValue;

        for (var i = 0; i < prefix.Length; i++)
        for (var j = i + l - 1; j < i + r && j < prefix.Length; j++)
        {
            var subSum = prefix[j] - prefix.ElementAtOrDefault(i - 1);
            if (subSum > 0)
                result = Math.Min(result, subSum);
        }

        return result != int.MaxValue ? result : -1;
    }
}