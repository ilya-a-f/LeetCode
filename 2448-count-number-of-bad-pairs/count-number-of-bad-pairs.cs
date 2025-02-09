public class Solution
{
    public long CountBadPairs(int[] nums)
    {
        var goodPairs = nums
            .Select((num, i) => num - i)
            .GroupBy(diff => diff)
            .Select(gr => 1L * gr.Count())
            .Sum(n => n * (n - 1) / 2);

        var n = 1L * nums.Length;
        var allPairs = n * (n - 1) / 2;
        return allPairs - goodPairs;
    }
}