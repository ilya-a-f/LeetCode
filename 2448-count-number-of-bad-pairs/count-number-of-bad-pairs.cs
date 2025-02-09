public class Solution
{
    public long CountBadPairs(int[] nums)
    {
        var sum = nums.Select((num, i) => num - i)
            .GroupBy(diff => diff, (_, gr) => gr.Count())
            .Sum(n => 1L * n * (n - 1) / 2);

        var n = 1L * nums.Length;
        return n * (n - 1) / 2 - sum;
    }
}