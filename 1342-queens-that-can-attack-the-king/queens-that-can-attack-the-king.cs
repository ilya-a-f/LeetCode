public class Solution
{
    public IList<IList<int>> QueensAttacktheKing(int[][] queens, int[] king)
    {
        var tuples = queens.Select(q => (q[0], q[1]));
        var set = new HashSet<(int, int)>(tuples);
        var result = new List<IList<int>>();

        for (var dx = -1; dx <= +1; dx++)
        for (var dy = -1; dy <= +1; dy++)
        {
            if (dx == 0 && dy == 0)
                continue;

            var (x, y) = (king[0], king[1]);

            for (; IsValid(x, y); x += dx, y += dy)
            {
                if (set.Contains((x, y)))
                {
                    result.Add([x, y]);
                    break;
                }
            }
        }

        return result;

        static bool IsValid(int x, int y) =>
            x >= 0 && x < 8 &&
            y >= 0 && y < 8;
    }
}