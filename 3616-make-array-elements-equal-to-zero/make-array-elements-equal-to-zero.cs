public class Solution
{
    public int CountValidSelections(int[] nums)
    {
        var result = 0;
        var prefix = 0;
        var suffix = nums.Sum();

        foreach (var num in nums)
        {
            prefix += num;
            suffix -= num;

            if (num != 0)
                continue;

            result += Math.Abs(prefix - suffix) switch
            {
                0 => 2,
                1 => 1,
                _ => 0,
            };
        }

        return result;
    }
}