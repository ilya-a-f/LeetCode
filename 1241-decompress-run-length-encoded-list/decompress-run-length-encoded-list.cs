public class Solution {
    public int[] DecompressRLElist(int[] nums) => nums
        .Chunk(2)
        .SelectMany(c => Enumerable.Repeat(c[1], c[0]))
        .ToArray();
}