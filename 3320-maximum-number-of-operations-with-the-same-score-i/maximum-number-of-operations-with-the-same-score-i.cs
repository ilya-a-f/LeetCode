public class Solution
{
    public int MaxOperations(int[] nums, int? score = null) =>
        nums.Chunk(2).TakeWhile(c => c.Length == 2 && (score ?? c.Sum()) == (score = c.Sum())).Count();
}