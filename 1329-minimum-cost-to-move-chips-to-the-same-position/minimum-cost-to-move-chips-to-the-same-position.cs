public class Solution
{
    public int MinCostToMoveChips(int[] position)
    {
        var cnt = position.Count(int.IsEvenInteger);
        return Math.Min(cnt, position.Length - cnt);
    }
}