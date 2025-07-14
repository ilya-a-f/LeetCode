public class Solution
{
    public int MinCostToMoveChips(int[] position)
    {
        var evn = position.Count(int.IsEvenInteger);
        return Math.Min(evn, position.Length - evn);
    }
}