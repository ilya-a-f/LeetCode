public class Solution
{
    public int WaysToMakeFair(int[] nums)
    {
        var result = 0;
        var prefix = 0;
        var suffix = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            suffix += SignedValue(i);
        }

        for (var i = 0; i < nums.Length; i++)
        {
            suffix -= SignedValue(i);
            result += suffix == prefix ? 1 : 0;
            prefix += SignedValue(i);
        }

        return result;

        int SignedValue(int i) =>
            int.IsEvenInteger(i) ? +nums[i] : -nums[i];
    }
}