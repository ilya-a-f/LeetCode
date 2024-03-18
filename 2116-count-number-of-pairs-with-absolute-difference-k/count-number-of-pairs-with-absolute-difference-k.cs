public class Solution
{
    public int CountKDifference(int[] nums, int k)
    {
        var d = nums
            .GroupBy(n => n)
            .ToDictionary(g => g.Key, g => g.Count());

        return nums.Sum(n =>
            d.GetValueOrDefault(n - k) +
            d.GetValueOrDefault(n + k)) / 2;
    }
}