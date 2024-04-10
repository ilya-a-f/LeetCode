public class Solution
{
    public int MinimumCost(int[] nums)
    {
        var min1 = int.MaxValue;
        var min2 = int.MaxValue;

        foreach (var num in nums.Skip(1))
        {
            min2 = Math.Min(min2, Math.Max(min1, num));
            min1 = Math.Min(min1, num);
            // Console.WriteLine($"{num} {min1} {min2}");
        }

        return nums[0] + min1 + min2;
    }
}