public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var balanceR = 0;
        var balanceL = 0;

        for (var i = 0; i < nums.Length; i++)
            balanceR += Delta(nums, i);

        for (var i = 0; i < nums.Length; i++)
        {
            balanceR -= Delta(nums, i);

            if (balanceR == balanceL)
                result += 1;

            balanceL += Delta(nums, i);
        }

        return result;
    }

    public static int Delta(int[] nums, int i) =>
        int.IsEvenInteger(i) ? +nums[i] : -nums[i];
}