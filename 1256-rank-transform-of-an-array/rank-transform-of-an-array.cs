public class Solution
{
    public int[] ArrayRankTransform(int[] arr)
    {
        var ranks = new Dictionary<int, int>();

        foreach (var num in arr.Distinct().Order())
            ranks[num] = ranks.Count + 1;

        return arr.Select(a => ranks[a]).ToArray();
    }
}