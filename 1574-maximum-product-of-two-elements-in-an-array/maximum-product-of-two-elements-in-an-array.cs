public class Solution
{
    public int MaxProduct(int[] nums)
    {
        var max1 = 0;
        var max2 = 0;

        foreach (var num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, num));
	        max1 = Math.Max(max1, num);
        }

        return (max1 - 1) * (max2 - 1);
    }
}