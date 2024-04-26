public class Solution
{
    public int MaximumDifference(int[] nums)
    {
        var maxDif = 0;
        var minNum = int.MaxValue;

        foreach (var num in nums)
        {
            maxDif = Math.Max(maxDif, num - minNum);
            minNum = Math.Min(minNum, num);
        }

        return maxDif == 0 ? -1 : maxDif;
    }
}