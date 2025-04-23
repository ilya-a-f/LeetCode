public class Solution
{
    public int CountLargestGroup(int n) => Enumerable.Range(1, n)
        .GroupBy(i => i.ToString().Sum(d => d - '0'))
        .GroupBy(c => c.Count())
        .MaxBy(c => c.Key)
        .Count();
}