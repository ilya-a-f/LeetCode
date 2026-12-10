public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var balanceR = 0;
        var balanceL = 0;

        for (var i = 0; i < nums.Length; i++)
            balanceR += Sign(i) * nums[i];

        for (var i = 0; i < nums.Length; i++)
        {
            balanceR -= Sign(i) * nums[i];
            result += balanceR == balanceL ? 1 : 0;
            balanceL += Sign(i) * nums[i];
        }

        return result;

        static int Sign(int i) => i % 2 == 0 ? +1 : -1;
    }
}