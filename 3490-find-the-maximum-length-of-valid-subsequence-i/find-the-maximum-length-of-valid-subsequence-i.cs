public class Solution
{
    public int MaximumLength(int[] nums)
    {
        var alter = 0;
        int? prev = null;
        var result = nums.Count(int.IsOddInteger);
        result = Math.Max(result, nums.Length - result);

        foreach (var num in nums)
        {
            if (((num ^ prev) & 1) != 0)
            {
                result = Math.Max(result, ++alter);
                prev = num;
            }
        }

        return result;
    }
}