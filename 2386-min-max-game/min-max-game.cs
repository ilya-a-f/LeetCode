public class Solution
{
    public int MinMaxGame(int[] nums)
    {
        while (nums.Length > 1)
        {
            nums = Enumerable.Range(0, nums.Length / 2)
                .Select(i =>
                {
                    Func<int, int, int> f = int.IsEvenInteger(i) ? Math.Min : Math.Max;
                    return f(nums[i * 2], nums[i * 2 + 1]);
                }).ToArray();
        }

        return nums[0];
    }
}