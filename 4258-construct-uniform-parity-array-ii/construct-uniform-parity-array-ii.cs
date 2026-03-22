public class Solution
{
    public bool UniformArray(int[] nums1)
    {
        var min = nums1.Min();

        foreach (var num in nums1)
        {
            if (int.IsEvenInteger(min) &&
                int.IsOddInteger(num))
                return false;
        }

        return true;
    }
}