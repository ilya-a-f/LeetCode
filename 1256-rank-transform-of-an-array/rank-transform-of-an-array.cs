public class Solution
{
    public int[] ArrayRankTransform(int[] arr) => arr
        .Select((elem, idx) => (elem, idx))
        .GroupBy(p => p.elem, p => p.idx)
        .OrderBy(gr => gr.Key)
        .Select((gr, i) => (rank: i + 1, indexes: gr))
        .SelectMany(p => p.indexes, (p, index) => (p.rank, index))
        .OrderBy(p => p.index)
        .Select(p => p.rank)
        .ToArray();
}