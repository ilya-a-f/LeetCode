public class Solution
{
    public int[] CountBits(int n) =>
        Enumerable.Range(0, n + 1)
            .Select(i => int.PopCount(i))
            .ToArray();
}