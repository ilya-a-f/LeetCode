public class Solution {
    public int[] NumberGame(int[] nums) => nums
        .Order().Chunk(2).SelectMany(c => new[] { c[1], c[0]}).ToArray();
}