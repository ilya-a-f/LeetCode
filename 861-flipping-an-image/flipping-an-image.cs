public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image)
    {
        foreach (Span<int> row in image)
        {
            row.Reverse();
            foreach (ref var p in row)
                p ^= 1;
        }

        return image;
    }
}