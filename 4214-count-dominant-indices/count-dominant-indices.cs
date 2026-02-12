public class Solution
{
    public int DominantIndices(int[] nums)
    {
        var sum = 0d;
        var result = 0;

        for (var i = 1; i <= nums.Length; i++)
        {
            sum += nums[^i];

            if (nums[^i] > sum / i)
                result += 1;
        }

        return result;
    }
}