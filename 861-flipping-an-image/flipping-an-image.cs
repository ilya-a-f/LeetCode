public class Solution
{
    public int[][] FlipAndInvertImage(int[][] image) => image
        .Select(row => row.Reverse().Select(p => 1 - p).ToArray())
        .ToArray();
}