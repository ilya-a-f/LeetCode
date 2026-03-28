public class Solution
{
    public int MinAbsoluteDifference(int[] nums)
    {
        var i1 = null as int?;
        var i2 = null as int?;
        var result = int.MaxValue;

        for (var i = 0; i < nums.Length; i++)
        {
            i1 = nums[i] == 1 ? i : i1;
            i2 = nums[i] == 2 ? i : i2;

            if (i1.HasValue && i2.HasValue)
            {
                var diff = Math.Abs((int)(i1 - i2));
                result = Math.Min(result, diff);
            }
        }

        return result == int.MaxValue ? -1 : result;
    }
}