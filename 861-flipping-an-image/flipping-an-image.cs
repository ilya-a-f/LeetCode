public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image)
    {
        foreach (var row in image)
        {
            row.AsSpan().Reverse();
            foreach (ref var p in row.AsSpan())
                p ^= 1;
        }

        return image;
    }
}