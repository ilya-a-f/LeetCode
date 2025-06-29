public class Solution
{
    public IList<IList<int>> GroupThePeople(int[] groupSizes) => Enumerable
        .Range(0, groupSizes.Length)
        .GroupBy(i => groupSizes[i])
        .SelectMany(g => g.Chunk(g.Key))
        .ToList<IList<int>>();
}