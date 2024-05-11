public class Solution
{
    public int AlternatingSubarray(int[] nums)
    {
        var result = 1;
        var length = 1;
        var prev = nums[0];

        foreach (var num in nums.Skip(1))
        {
            if (num == prev + (int.IsOddInteger(length) ? +1 : -1))
                length += 1;
            else if (num == prev + 1)
                length = 2;
            else
                length = 1;

            result = Math.Max(result, length);
            prev = num;
        }

        return result > 1 ? result : -1;
    }
}