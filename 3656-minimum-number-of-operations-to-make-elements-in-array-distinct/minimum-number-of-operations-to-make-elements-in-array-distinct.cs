public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var distinct = new HashSet<int>();
        nums.Reverse().TakeWhile(distinct.Add).Count();
        return (nums.Length - distinct.Count + 2) / 3;
    }
}