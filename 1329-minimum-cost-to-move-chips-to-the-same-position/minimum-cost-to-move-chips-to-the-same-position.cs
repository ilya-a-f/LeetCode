public class Solution
{
    public int MinCostToMoveChips(int[] position) =>
        Math.Min(position.Count(int.IsEvenInteger), position.Count(int.IsOddInteger));
}