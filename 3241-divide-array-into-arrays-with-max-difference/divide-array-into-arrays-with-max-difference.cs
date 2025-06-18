public class Solution
{
    public int[][] DivideArray(int[] nums, int k)
    {
        var result = nums.Order().Chunk(3).ToArray();
        if (result.Any(r => r[^1] - r[0] > k))
            return [];

        return result;
    }
}