public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image)
    {
        Array.ForEach(image, row =>
        {
            var span = row.AsSpan();
            span.Reverse();
            foreach (ref var p in span)
                p ^= 1;
        });

        return image;
    }
}