public class Solution
{
    public int MinMaxGame(int[] nums)
    {
        while (nums.Length > 1)
        {
            var newNums = new int[nums.Length / 2];

            for (var i = 0; i < newNums.Length; i++)
            {
                Func<int, int, int> func = int.IsEvenInteger(i) ? Math.Min : Math.Max;
                newNums[i] = func(nums[i * 2], nums[i * 2 + 1]);
            }

            nums = newNums;
        }

        return nums[0];
    }
}