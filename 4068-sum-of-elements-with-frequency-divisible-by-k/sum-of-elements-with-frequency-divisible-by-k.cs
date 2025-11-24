public class Solution
{
    public int SumDivisibleByK(int[] nums, int k) => nums
        .GroupBy(num => num)
        .Where(g => g.Count() % k == 0)
        .Sum(g => g.Count() * g.Key);
}