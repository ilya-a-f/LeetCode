public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var prefix = 0;
        var suffix = 0;

        for (var i = 0; i < nums.Length; i++)
            suffix += Delta(nums, i);

        for (var i = 0; i < nums.Length; i++)
        {
            suffix -= Delta(nums, i);

            if (suffix == prefix)
                result += 1;

            prefix += Delta(nums, i);
        }

        return result;
    }

    public static int Delta(int[] nums, int i) =>
        int.IsEvenInteger(i) ? +nums[i] : -nums[i];
}