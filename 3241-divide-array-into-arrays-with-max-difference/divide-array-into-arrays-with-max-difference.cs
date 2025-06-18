public class Solution
{
    public int[][] DivideArray(int[] nums, int k)
    {
        var result = nums.Order().Chunk(3).ToArray();

        if (Array.TrueForAll(result, r => r[^1] - r[0] <= k))
            return result;
        else
            return [];
    }
}