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
            var r = customfunction.f(row, col);

            if (r == z)
                result.Add(new[] { row, col });

            row -= r >= z ? 1 : 0;
            col += r <= z ? 1 : 0;
        }

        return result;
    }
}