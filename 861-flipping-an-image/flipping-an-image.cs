public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image)
    {
        foreach (var row in image)
        {
            Array.Reverse(row);
            foreach (ref var p in row.AsSpan())
                p ^= 1;
        }

        return image;
    }
}