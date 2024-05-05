public class Solution
{
    public int MissingInteger(int[] nums)
    {
        var prev = nums.First() - 1;
        var hset = nums.ToHashSet();
        var psum = nums.TakeWhile(num => prev + 1 == (prev = num)).Sum();
        return Enumerable.Range(psum, nums.Length + 1).SkipWhile(hset.Contains).First();
    }
}