public class Solution
{
    public int AlternatingSubarray(int[] nums)
    {
        var result = 0;
        var length = 0;
        int? prev = null;

        foreach (var num in nums)
        {
            length = (num - prev) switch
            {
                -1 when int.IsEvenInteger(length) => length + 1,
                +1 when int.IsOddInteger(length) => length + 1,
                +1 => 2,
                 _ => 1,
            };

            result = Math.Max(result, length);
            prev = num;
        }

        return result > 1 ? result : -1;
    }
}