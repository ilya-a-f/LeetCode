public class Solution
{
    public IList<IList<int>> FindSolution(CustomFunction customfunction, int z)
    {
        var (row, col) = (1, 1);
        var result = new List<IList<int>>();

        while (customfunction.f(row, col) < z)
            row += 1;

        while (row > 0)
        {
            var r = customfunction.f(row, col) - z;

            if (r == 0)
                result.Add(new[] { row, col });

            if (r < 0)
                col += 1;
            else
                row -= 1;
        }

        return result;
    }
}