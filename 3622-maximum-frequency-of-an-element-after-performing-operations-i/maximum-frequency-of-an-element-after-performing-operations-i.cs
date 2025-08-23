public class Solution
{
    public int MaxFrequency(int[] nums, int k, int numOperations)
    {
        var result = 0;
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
        {
            result = Math.Max(result, CheckValue(nums[i]));
            result = Math.Max(result, CheckValue(nums[i] - k));
            result = Math.Max(result, CheckValue(nums[i] + k));
        }

        return result;

        int CheckValue(int candidate)
        {
            var lowerBoundCandidate = nums.LowerBound(candidate);
            var upperBoundCandidate = nums.UpperBound(candidate);
            var lowerBoundMinimum = nums.LowerBound(candidate - k);
            var upperBoundMaximum = nums.UpperBound(candidate + k);
            var candidateFrequency = upperBoundCandidate - lowerBoundCandidate;
            var additionalFrequence = upperBoundMaximum - lowerBoundMinimum - candidateFrequency;
            additionalFrequence = Math.Min(additionalFrequence, numOperations);
            return candidateFrequency + additionalFrequence;
        }
    }
}

public static class Extensions
{
    public static int LowerBound(this int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] < target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }

    public static int UpperBound(this int[] nums, int target)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (nums[mid] <= target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}