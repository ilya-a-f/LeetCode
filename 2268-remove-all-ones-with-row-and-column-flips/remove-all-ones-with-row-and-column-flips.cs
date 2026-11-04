public class Solution
{
    public bool RemoveOnes(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;

        foreach (var row in grid)
        {
            var sum = grid[0].Zip(row).Sum(p => p.First ^ p.Second);
            if (sum != 0 && sum != n)
                return false;
        }

        return true;
    }
}