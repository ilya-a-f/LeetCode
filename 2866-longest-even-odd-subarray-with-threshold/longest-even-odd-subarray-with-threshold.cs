public class Solution
{
    public int LongestAlternatingSubarray(int[] nums, int threshold)
    {
        var result = 0;
        var length = 0;
        int? prev = null;

        foreach (var num in nums)
        {
            if (num > threshold)
            {
                length = 0;
                prev = null;
            }
            else if (prev == null || prev != null && int.IsEvenInteger(num + prev.Value))
            {
                length = int.IsEvenInteger(num) ? 1 : 0;
                prev = int.IsEvenInteger(num) ? num : null;
            }
            else
            {            
                length += 1;
                prev = num;
            }

            result = Math.Max(result, length);
        }

        return result;
    }
}