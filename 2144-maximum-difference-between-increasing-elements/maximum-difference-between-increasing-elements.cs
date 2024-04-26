public class Solution
{
    public int MaximumDifference(int[] nums)
    {
        var maxDif = 0;
        var minNum = int.MaxValue;

        foreach (var num in nums)
        {
            minNum = Math.Min(minNum, num);
            maxDif = Math.Max(maxDif, num - minNum);
        }

        return maxDif == 0 ? -1 : maxDif;
    }
}