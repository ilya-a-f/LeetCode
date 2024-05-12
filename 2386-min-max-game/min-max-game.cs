public class Solution
{
    public int MinMaxGame(int[] nums)
    {
        for (var i = nums.Length / 2; i >= 1; i /= 2)
        for (var j = 0; j < i; j++)
        {
            //Console.WriteLine($"{j} {j % 2 == 0}");
            Func<int, int, int> func = j % 2 == 0 ? Math.Min : Math.Max;
            nums[j] = func(nums[j * 2], nums[j * 2 + 1]);
        }

        return nums[0];
    }
}