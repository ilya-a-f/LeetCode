public class Solution
{
    public int MinCostToMoveChips(int[] position)
    {
        var even = position.Count(int.IsEvenInteger);
        return Math.Min(even, position.Length - even);
    }
}