public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image)
    {
        foreach (var row in image)
        {
            var span = row.AsSpan();
            span.Reverse();
            foreach (ref var p in span)
                p ^= 1;
        }

        return image;
    }
}