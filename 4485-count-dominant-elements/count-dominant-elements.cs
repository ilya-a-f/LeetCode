public class Solution
{
    public int CountDominantElements(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            var diffL = i - 1 >= 0 ? nums[i] - nums[i - 1] : 0;
            var diffR = i + 1 <  n ? nums[i] - nums[i + 1] : 0;
            result += diffL + diffR >= 0 ? 1 : 0;
        }

        return result;
    }
}