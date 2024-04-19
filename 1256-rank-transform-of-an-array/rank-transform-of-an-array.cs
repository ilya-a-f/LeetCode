public class Solution
{
    public int[] ArrayRankTransform(int[] arr)
    {
        var rank = new Dictionary<int, int>();

        foreach (var a in arr.Order())
            rank.TryAdd(a, rank.Count + 1);

        return arr.Select(a => rank[a]).ToArray();
    }
}