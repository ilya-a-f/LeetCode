public class Solution
{
    public int MinimumMoves(int[][] grid)
    {
        var emptyCells = new List<(int Row, int Col)>();
        var multiCells = new List<(int Row, int Col)>();

        for (var row = 0; row < grid.Length; row++)
        for (var col = 0; col < grid.Length; col++)
        {
            if (grid[row][col] == 0)
                emptyCells.Add((row, col));

            if (grid[row][col] > 1)
                multiCells.Add((row, col));
        }

        // Memo cache: key = (empty index, encoded remaining surplus state) -> minimal moves needed from this state onward
        var memo = new Dictionary<(int, long), int>();

        return Search(0);

        int Search(int empty)
        {
            if (empty == emptyCells.Count)
                return 0;

            // Encode current surplus values of multiCells into a single long (each value <= 9, so base-10 packing is safe)
            long stateKey = 0;
            long multiplier = 1;
            foreach (var m in multiCells)
            {
                stateKey += grid[m.Row][m.Col] * multiplier;
                multiplier *= 10;
            }

            var key = (empty, stateKey);
            if (memo.TryGetValue(key, out var cached))
                return cached; // reuse previously computed result for this identical sub-state

            var best = int.MaxValue;
            foreach (var multi in multiCells)
            {
                if (grid[multi.Row][multi.Col] > 1)
                {
                    grid[multi.Row][multi.Col] -= 1;
                    var distRow = Math.Abs(multi.Row - emptyCells[empty].Row);
                    var distCol = Math.Abs(multi.Col - emptyCells[empty].Col);
                    var result = distRow + distCol + Search(empty + 1); // recurse and combine cost
                    if (result < best) best = result;
                    grid[multi.Row][multi.Col] += 1;
                }
            }

            memo[key] = best; // cache result for this (empty index, state) combination
            return best;
        }
    }
}