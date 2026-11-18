using static System.Runtime.Intrinsics.X86.Bmi2;

public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var size = 1u << n;
        var grid = new int[size][];
        var mask = (1u << (n << 1)) - 1;

        for (var row = 0u; row < size; row++)
        for (var col = 0u; col < size; col++)
        {
            grid[row] ??= new int[size];

            var oddBits = ParallelBitDeposit(col, 0x55555555u) << 1;
            var evnBits = ParallelBitDeposit(col ^ row, 0x55555555u);
            grid[row][col] = (int)((oddBits | evnBits) ^ mask);
        }

        return grid;
    }
}