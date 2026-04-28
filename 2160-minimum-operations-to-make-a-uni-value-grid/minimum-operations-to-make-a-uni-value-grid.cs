public class Solution
{
    public int MinOperations(int[][] grid, int x)
    {
        var nums = grid.SelectMany(row => row);
        if (nums.Any(num => grid[0][0] % x != num % x))
            return -1;

        var length = grid.Length * grid[0].Length;
        var mid = nums.Order().ElementAt(length / 2);
        return nums.Sum(num => Math.Abs(num - mid) / x);
    }
}