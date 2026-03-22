public class Solution
{
    public bool UniformArray(int[] nums1)
    {
        var (odd, even) = (0, 0);
        
        foreach (var num in nums1)
        {
            odd += int.IsOddInteger(num) ? 1 : 0;
            even += int.IsEvenInteger(num) ? 1 : 0;
        }

        return true;
    }
}