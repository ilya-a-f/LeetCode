public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var suffixBalance = 0;
        var prefixBalance = 0;

        for (var i = 0; i < nums.Length; i++)
            suffixBalance += Sign(i) * nums[i];

        for (var i = 0; i < nums.Length; i++)
        {
            suffixBalance -= Sign(i) * nums[i];

            if (suffixBalance == prefixBalance)
                result += 1;

            prefixBalance += Sign(i) * nums[i];
        }

        return result;

        static int Sign(int i) => i % 2 == 0 ? +1 : -1;
    }
}