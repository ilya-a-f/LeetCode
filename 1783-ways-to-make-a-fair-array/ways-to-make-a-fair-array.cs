public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var balanceR = 0;
        var balanceL = 0;

        for (var i = 0; i < nums.Length; i++)
            balanceR += Delta(i);

        for (var i = 0; i < nums.Length; i++)
        {
            balanceR -= Delta(i);
            result += balanceR == balanceL ? 1 : 0;
            balanceL += Delta(i);
        }

        return result;

        int Delta(int i) => i % 2 == 0 ? +nums[i] : -nums[i];
    }
}