public class Solution
{
    public int[] ArrayRankTransform(int[] arr) => arr
        .Select((a, i) => (a, i))
        .GroupBy(p => p.a, p => p.i)
        .OrderBy(p => p.Key)
        .Select((p, i) => (rank: i + 1, indexes: p))
        .SelectMany(p => p.indexes, (p, index) => (p.rank, index))
        .OrderBy(p => p.index)
        .Select(p => p.rank)
        .ToArray();
}