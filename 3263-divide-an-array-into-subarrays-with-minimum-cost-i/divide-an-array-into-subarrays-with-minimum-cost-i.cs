public class Solution
{
    public int MinimumCost(int[] nums)
    {
        var min2nd = int.MaxValue;
        var min1st = int.MaxValue;

        foreach (var num in nums.Skip(1))
        {
            min2nd = Math.Min(min2nd, Math.Max(min1st, num));
            min1st = Math.Min(min1st, num);
        }

        return min1st + min2nd + nums.First();
    }
}