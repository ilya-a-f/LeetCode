public class Solution
{
    public int AlternatingSubarray(int[] nums)
    {
        var result = 1;
        var length = 1;

        foreach (var diff in nums.Skip(1).Zip(nums, (a, b) => a - b))
        {
            if (int.IsOddInteger(length) && diff == +1)
                length += 1;
            else if (int.IsEvenInteger(length) && diff == -1)
                length += 1;
            else if (diff == 1)
                length = 2;
            else
                length = 1;

            result = Math.Max(result, length);
        }

        return result > 1 ? result : -1;
    }
}