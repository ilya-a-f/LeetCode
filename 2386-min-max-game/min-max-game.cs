public class Solution
{
    public int MinMaxGame(int[] nums)
    {
        for (var n = nums.Length; n > 1; n /= 2)
        for (var i = 0; i < n / 2; i++)
        {
            var a = nums[i * 2];
            var b = nums[i * 2 + 1];
            Func<int, int, int> f = int.IsEvenInteger(i) ? Math.Min : Math.Max;
            nums[i] = f(a, b);
        }

        return nums[0];
    }
}