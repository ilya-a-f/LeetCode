public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var prefix = 0;
        var suffix = 0;

        for (var i = 0; i < nums.Length; i++)
            suffix += SignedValue(nums, i);

        for (var i = 0; i < nums.Length; i++)
        {
            suffix -= SignedValue(nums, i);

            if (suffix == prefix)
                result += 1;

            prefix += SignedValue(nums, i);
        }

        return result;
    }

    public int SignedValue(int[] nums, int i) =>
        int.IsEvenInteger(i) ? +nums[i] : -nums[i];
}