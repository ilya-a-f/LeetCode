public class Solution
{
    public int MatrixMedian(int[][] grid)
    {
        var m = grid.Length;
        var n = grid[0].Length;
        var left = int.MaxValue;
        var right = int.MinValue;
        var target = m * n / 2;
        Console.WriteLine(target);

        //Console.WriteLine(UpperBound([1, 2, 2, 3, 3, 3, 4], 5));
        // [1,1,1,2, 2, 3,3,3,4]

        foreach (var row in grid)
        {
            left = Math.Min(left, row[0]);
            right = Math.Max(right, row[^1]);
        }

        // for (var i = left; i <= right; i++)
        // {
        //     var count = Count(i);
        //     Console.WriteLine($"i={i} count={count} >={count > target}");
        // }

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var count = Count(mid);

            if (count > target)
                right = mid;
            else
                left = mid + 1;
        }

        return left;

        int Count(int candidate)
        {
            int count = 0;

            foreach (var row in grid)
                count += UpperBound(row, candidate);

            return count;
        }
    }

    public int UpperBound(int[] row, int target)
    {
        var left = 0;
        var right = row.Length;

        while (left < right)
        {
            var mid = (left + right) / 2;

            if (row[mid] <= target)
                left = mid + 1;
            else
                right = mid;
        }

        return left;
    }
}