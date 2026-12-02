public class Solution
{
    public IList<IList<int>> FindSolution(CustomFunction customfunction, int z)
    {
        var (lo, hi) = (1, 1000);

        while (lo < hi)
        {
            var mid = lo + (hi - lo) / 2;

            if (customfunction.f(mid, 1) < z)
                lo = mid + 1;
            else
                hi = mid;
        }

        var (row, col) = (lo, 1);
        var result = new List<IList<int>>();

        while (row > 0)
        {
            var v = customfunction.f(row, col);

            if (v == z)
                result.Add(new[] { row, col });

            row -= v >= z ? 1 : 0;
            col += v <= z ? 1 : 0;
        }

        return result;
    }
}