public class Solution
{
    public int AlternatingSubarray(int[] nums)
    {
        var result = 1;
        var length = 1;
        var prev = nums[0];

        foreach (var num in nums.Skip(1))
        {
            var diff = num - prev;
            if (int.IsEvenInteger(length) && diff == -1)
                length += 1;
            else if (int.IsOddInteger(length) && diff == +1)
                length += 1;
            else if (diff == 1)
                length = 2;
            else
                length = 1;

            result = Math.Max(result, length);
            prev = num;
        }

        return result > 1 ? result : -1;
    }
}