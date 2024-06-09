public class Solution
{
    public int LongestSquareStreak(int[] nums)
    {
        Array.Sort(nums);

        var result = -1;
        var maxNum = Math.Sqrt(int.MaxValue);

        for (var i = 0; i < nums.Length; i++)
        {
            var index = i;
            var streak = 1;

            while (int.IsPositive(index) && nums[index] <= maxNum)
            {
                var length = nums.Length - index - 1;
                var target = nums[index] * nums[index];
                index = Array.BinarySearch(nums, index + 1, length, target);

                if (int.IsPositive(index))
                {
                    streak += 1;
                    result = Math.Max(result, streak);
                }
            }
        }

        return result;
    }
}