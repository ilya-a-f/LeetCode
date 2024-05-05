public class Solution
{
    public int MinCostToMoveChips(int[] position) =>
        position.Distinct().Count() == 1 ? 0 : position
        .GroupBy(pos => pos % 2, (_, gr) => gr.Count())
        .Min();
}