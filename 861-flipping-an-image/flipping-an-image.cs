public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image) => image
        .Select(row => 
        {
            Array.Reverse(row);
            foreach (ref var p in row.AsSpan())
                p = 1 - p;

            return row;
        })
        .ToArray();
}