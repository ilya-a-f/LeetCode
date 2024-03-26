public class Solution
{
    public int MaxProduct(int[] nums)
    {
        int max1 = 0, max2 = 0;

        foreach (int num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, num));
            max1 = Math.Max(max1, num);
        }

        return (max1 - 1) * (max2 - 1);
    }
}