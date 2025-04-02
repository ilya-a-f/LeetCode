public class Solution
{
    public long MaximumTripletValue(int[] nums)
    {
        var maxNum = 0L;
        var maxDif = 0L;
        var result = 0L;

        foreach (var num in nums)
        {
            result = Math.Max(result, maxDif * num);
            maxDif = Math.Max(maxDif, maxNum - num);
            maxNum = Math.Max(maxNum, num);
        }

        return result;
    }
}