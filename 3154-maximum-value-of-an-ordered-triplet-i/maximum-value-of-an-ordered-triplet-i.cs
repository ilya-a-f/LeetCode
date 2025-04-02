public class Solution
{
    public long MaximumTripletValue(int[] nums)
    {
        var maxVal = 0L;
        var maxDif = 0L;
        var result = 0L;

        foreach (var num in nums)
        {
            result = Math.Max(result, maxDif * num);
            maxDif = Math.Max(maxDif, maxVal - num);
            maxVal = Math.Max(maxVal, num);
        }

        return result;
    }
}