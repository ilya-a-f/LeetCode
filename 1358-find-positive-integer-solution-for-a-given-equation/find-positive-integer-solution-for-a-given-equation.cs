public class Solution
{
    public IList<IList<int>> FindSolution(CustomFunction customfunction, int z)
    {
        var result = new List<IList<int>>();

        int row = 1, col = 1;

        while (customfunction.f(row, col) < z)
            row += 1;
        
        while (row > 0)
        {
            var r = customfunction.f(row, col) - z;
            if (r == 0)
                result.Add([row, col]);
            
            if (r < 0)
                col += 1;
            else
                row -= 1;
        }

        return result;
    }
}