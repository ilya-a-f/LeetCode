public class Solution
{
    public int DistributeCandies(int[] candyType) =>
        Math.Min(candyType.Length / 2, candyType.GroupBy(c => c).Count());
}