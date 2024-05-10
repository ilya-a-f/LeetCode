public class Solution
{
    public bool CanMakeSquare(char[][] grid)
    {
        Func<char, bool> predicate = ch => ch == 'B';

        return
            Count(0, 1, 0, 1) != 2 ||
            Count(0, 1, 1, 2) != 2 ||
            Count(1, 2, 0, 1) != 2 ||
            Count(1, 2, 1, 2) != 2;

        int Count(int i0, int i1, int j0, int j1)
        {
            var count = 0;

            for (var i = i0; i <= i1; i++)
            for (var j = j0; j <= j1; j++)
            {
                count += (predicate(grid[i][j]) ? 1 : 0);
            }

            return count;
        }
    }
}