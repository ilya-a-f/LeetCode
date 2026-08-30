public class Solution
{
    public int MinimumDeletions(int[] nums)
    {
        var indexOfMin = nums.IndexOf(nums.Min());
        var indexOfMax = nums.IndexOf(nums.Max());

        var (minLeft, minRight) = (indexOfMin + 1, nums.Length - indexOfMin);
        var (maxLeft, maxRight) = (indexOfMax + 1, nums.Length - indexOfMax);

        // // single element
        // if (indexOfMin == indexOfMax)
        //     return Math.Min(minLeft, minRight);

        var mostLeft = Math.Min(minLeft, maxLeft);
        var mostRight = Math.Min(minRight, maxRight);
        var result = mostLeft + mostRight;

        result = Math.Min(result, Math.Max(minLeft, maxLeft));
        result = Math.Min(result, Math.Max(minRight, maxRight));
        return result;
    }
}