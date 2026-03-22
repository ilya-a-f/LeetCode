public class Solution
{
    public bool UniformArray(int[] nums1)
    {
        var min = int.MaxValue;
        var hasOddInteger = false;

        foreach (var num in nums1)
        {
            min = Math.Min(min, num);
            hasOddInteger |= int.IsOddInteger(num);
        }

        return int.IsOddInteger(min) || !hasOddInteger;
    }
}