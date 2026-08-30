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

        var result = left + 1 + nums.Length - right;

        result = Math.Min(result, Math.Max(indexOfMin + 1, indexOfMax + 1));
        result = Math.Min(result, Math.Max(nums.Length - indexOfMin, nums.Length - indexOfMax));
        return result;
    }
}