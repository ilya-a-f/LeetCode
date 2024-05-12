public class Solution
{
    public int MinMaxGame(int[] nums)
    {
        for (var i = nums.Length; i > 1; i /= 2)
        for (var j = 0; j < i / 2; j++)
        {
            Func<int, int, int> func = j % 2 == 0 ? Math.Min : Math.Max;
            nums[j] = func(nums[j * 2], nums[j * 2 + 1]);
        }

        return nums[0];
    }
}