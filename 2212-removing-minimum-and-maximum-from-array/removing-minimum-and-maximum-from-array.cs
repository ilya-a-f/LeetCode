public class Solution
{
    public int MinimumDeletions(int[] nums)
    {
        var (indexOfMin, indexOfMax) = (0, 0);

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] < nums[indexOfMin])
                indexOfMin = i;

            if (nums[i] > nums[indexOfMax])
                indexOfMax = i;
        }

        var left = Math.Min(indexOfMin, indexOfMax);
        var right = Math.Max(indexOfMin, indexOfMax);

        // remove both from left
        var result = left + 1 + nums.Length - right;
        // remove both from right
        result = Math.Min(result, nums.Length - left);
        // remove from nearest end
        result = Math.Min(result, right + 1);
        return result;
    }
}