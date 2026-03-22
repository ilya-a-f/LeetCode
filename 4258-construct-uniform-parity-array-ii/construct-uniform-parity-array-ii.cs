public class Solution
{
    public bool UniformArray(int[] nums1)
    {
        var foundOdd = false;
        var min = int.MaxValue;

        foreach (var num in nums1)
        {
            min = Math.Min(min, num);
            foundOdd |= int.IsOddInteger(num);
        }

        return int.IsOddInteger(min) || !foundOdd;
    }
}