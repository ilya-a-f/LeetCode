public class Solution
{
    const char Box = '#';
    const char Bomb = '*';
    const char Empty = '-';

    public char[][] FinalGrid(char[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var bombs = FindBombs();
        var bombLookup = new HashSet<(int, int)>(bombs); // O(1) "is there a bomb here" check

        // newBoxCells: cells that just received a box via gravity (candidates for a NEW explosion).
        // pendingCols: columns that still need a gravity re-check next round.
        // null on both means "first round" -> we don't know yet, so check everything once.
        List<(int Row, int Col)> newBoxCells = null;
        HashSet<int> pendingCols = null;

        HashSet<int> movedCols;
        do
        {
            var explodedCols = DoExplosions();
            movedCols = DoGravity(explodedCols);
        }
        while (movedCols.Count > 0);

        return grid;

        char CellAt(int row, int col) =>
            row >= 0 && row < m &&
            col >= 0 && col < n ?
            grid[row][col] : '\0';

        List<(int Row, int Col)> FindBombs()
        {
            var bombs = new List<(int, int)>();

            for (var r = 0; r < m; r++)
            for (var c = 0; c < n; c++)
            {
                if (grid[r][c] == Bomb)
                    bombs.Add((r, c));
            }

            return bombs;
        }

        // A bomb can only newly start exploding when a box lands orthogonally next to it,
        // so after round 1 we only need to look at bombs touching cells that just gained a box.
        IEnumerable<(int, int)> GetCandidateBombs()
        {
            var seen = new HashSet<(int, int)>();
            foreach (var (r, c) in newBoxCells)
            {
                var n1 = (r - 1, c); var n2 = (r + 1, c); var n3 = (r, c - 1); var n4 = (r, c + 1);
                if (bombLookup.Contains(n1) && seen.Add(n1)) yield return n1;
                if (bombLookup.Contains(n2) && seen.Add(n2)) yield return n2;
                if (bombLookup.Contains(n3) && seen.Add(n3)) yield return n3;
                if (bombLookup.Contains(n4) && seen.Add(n4)) yield return n4;
            }
        }

        HashSet<int> DoExplosions()
        {
            var explosions = new Queue<(int, int)>();

            // First round: must test every bomb. Later rounds: only bombs near a newly placed box.
            IEnumerable<(int, int)> candidates = newBoxCells == null ? bombs : GetCandidateBombs();

            foreach (var (r, c) in candidates)
            {
                if (CellAt(r - 1, c) == Box ||
                    CellAt(r + 1, c) == Box ||
                    CellAt(r, c - 1) == Box ||
                    CellAt(r, c + 1) == Box)
                    explosions.Enqueue((r, c));
            }

            var destroyedCols = new HashSet<int>(); // columns that just gained a new gap

            while (explosions.Count > 0)
            {
                var (row, col) = explosions.Dequeue();

                for (var r = row - 1; r <= row + 1; r++)
                for (var c = col - 1; c <= col + 1; c++)
                {
                    if (CellAt(r, c) == Box)
                    {
                        grid[r][c] = Empty;
                        destroyedCols.Add(c);
                    }
                }
            }

            return destroyedCols;
        }

        HashSet<int> DoGravity(HashSet<int> explodedCols)
        {
            // Only columns that just got a new gap, or still had a box falling last round, can move.
            HashSet<int> columnsToCheck;
            if (pendingCols == null)
            {
                columnsToCheck = new HashSet<int>();
                for (var c = 0; c < n; c++) columnsToCheck.Add(c); // first pass: scan everything
            }
            else
            {
                columnsToCheck = new HashSet<int>(explodedCols);
                columnsToCheck.UnionWith(pendingCols);
            }

            var moved = new HashSet<int>();
            newBoxCells = new List<(int, int)>();

            foreach (var c in columnsToCheck)
            for (var r = m - 2; r >= 0; r--)
            {
                if (grid[r][c] == Box && grid[r + 1][c] == Empty)
                {
                    grid[r + 1][c] = Box;
                    grid[r][c] = Empty;
                    moved.Add(c);
                    newBoxCells.Add((r + 1, c));
                }
            }

            pendingCols = moved;
            return moved;
        }
    }
}