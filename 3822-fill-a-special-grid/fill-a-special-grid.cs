using static System.Runtime.Intrinsics.X86.Bmi2;

public class Solution
{
    public int[][] SpecialGrid(int n)
    {
        var size = 1u << n;
        var mask = (1u << n) - 1;
        var grid = new int[size][];

        for (var row = 0u; row < size; row++)
        for (var col = 0u; col < size; col++)
        {
            grid[row] ??= new int[size];

            var evnBits = ParallelBitDeposit(mask ^ col ^ row, 0x55555555u);
            var oddBits = ParallelBitDeposit(mask ^ col, 0xAAAAAAAAu);
            grid[row][col] = (int)(evnBits | oddBits);
        }

        return grid;
    }
}