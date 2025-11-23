public class Solution
{
    public int SumDivisibleByK(int[] nums, int k) => nums
        .GroupBy(num => num)
        .Where(gr => gr.Count() % k == 0)
        .Sum(gr => gr.Key * gr.Count());
}