public class Solution
{
    public int MaxProduct(int[] nums)
    {
        var max1 = int.MinValue;
        var max2 = int.MinValue;

        foreach (var num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, num));
	        max1 = Math.Max(max1, num);
        }

        return (max1 - 1) * (max2 - 1);        
    }
}