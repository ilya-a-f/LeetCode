public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var set = new HashSet<int>();
        var count = nums.Reverse().TakeWhile(set.Add).Count();
        return (nums.Length - count + 2) / 3;
    }
}