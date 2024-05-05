public class Solution
{
    public int MinCostToMoveChips(int[] pos) =>
        Math.Min(pos.Count(int.IsEvenInteger), pos.Count(int.IsOddInteger));
}