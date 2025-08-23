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
            var lowerBoundCandidate = nums.BinarySearch(num => num >= candidate);
            var upperBoundCandidate = nums.BinarySearch(num => num >  candidate);
            var lowerBoundMinimum = nums.BinarySearch(num => num >= candidate - k);
            var upperBoundMaximum = nums.BinarySearch(num => num >  candidate + k);
            var candidateFrequency = upperBoundCandidate - lowerBoundCandidate;
            var additionalFrequence = upperBoundMaximum - lowerBoundMinimum - candidateFrequency;
            additionalFrequence = Math.Min(additionalFrequence, numOperations);
            return candidateFrequency + additionalFrequence;
        }
    }
}

public static class Extensions
{
    public static int BinarySearch(this int[] nums, Predicate<int> predicate)
    {
        var left = 0;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (predicate(nums[mid]))
                right = mid;
            else
                left = mid + 1;
        }

        return left;
    }
}