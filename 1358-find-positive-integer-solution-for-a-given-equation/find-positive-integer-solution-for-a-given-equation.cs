public class Solution
{
    public IList<IList<int>> FindSolution(CustomFunction customfunction, int z)
    {
        var result = new List<IList<int>>();
        var (row, col) = (1, 1);

        while (customfunction.f(row, col) < z)
            row += 1;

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