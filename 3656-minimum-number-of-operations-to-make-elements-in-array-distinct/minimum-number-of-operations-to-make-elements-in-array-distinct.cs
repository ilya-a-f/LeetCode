public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var set = new HashSet<int>();
        var distinct = nums.Reverse().TakeWhile(set.Add).Count();
        return (nums.Length - distinct + 2) / 3;
    }
}