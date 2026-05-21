public class Solution
{
    [Flags]
    enum Dir : byte
    {
        None  = 0,
        Up    = 1,
        Down  = 2,
        Left  = 4,
        Right = 8,
    }

    const int Empty  = 0;
    const int Object = 1;

    public int NumberOfCleanRooms(int[][] room)
    {
        var result = 0;
        var n = room.Length;
        var m = room[0].Length;
        var visited = new Dir[n, m];
        var (row, col, dir) = (0, 0, Dir.Right);

        while ((visited[row, col] & dir) == 0)
        {
            if (visited[row, col] == Dir.None)
                result += 1;

            visited[row, col] |= dir;
            (row, col, dir) = Move(row, col, dir);
        }

        return result;

        (int, int, Dir) Move(int row, int col, Dir dir)
        {
            // try move forward
            var (rowNext, colNext) = dir switch
            {
                Dir.Up    => (row - 1, col),
                Dir.Down  => (row + 1, col),
                Dir.Left  => (row, col - 1),
                Dir.Right => (row, col + 1),
                _ => throw new InvalidOperationException("Invalid state"),
            };

            if (rowNext >= 0 && rowNext < n &&
                colNext >= 0 && colNext < m &&
                room[rowNext][colNext] == Empty)
                return (rowNext, colNext, dir);

            // else rotate clockwise
            var dirNext = dir switch
            {
                Dir.Up    => Dir.Right,
                Dir.Down  => Dir.Left,
                Dir.Left  => Dir.Up,
                Dir.Right => Dir.Down,
                _ => throw new InvalidOperationException("Invalid state"),
            };

            return (row, col, dirNext);
        }
    }
}