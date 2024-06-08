public class Solution
{
    public int LongestSquareStreak(int[] nums)
    {
        var result = -1;
        var maxNum = (int)Math.Sqrt(int.MaxValue);
        Array.Sort(nums);

        for (var i = 0; i < nums.Length; i++)
        {
            var index = i;
            var streak = 1;

            while (nums[index] <= maxNum)
            {
                var length = nums.Length - index - 1;
                var target = nums[index] * nums[index];
                index = Array.BinarySearch(nums, index + 1, length, target);

                if (index >= 0)
                    result = Math.Max(result, ++streak);
                else
                    break;
            }
        }

        return result;
    }
}