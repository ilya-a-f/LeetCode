public class Solution
{
    public bool UniformArray(int[] nums1)
    {
        var min = nums1.Min();

        if (int.IsOddInteger(min))
            return true;

        foreach (var num in nums1)
        {
            if (int.IsOddInteger(num))
                return false;
        }

        return true;
    }
}