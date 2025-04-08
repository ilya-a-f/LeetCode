public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var distinct = new HashSet<int>();
        nums.Reverse().All(distinct.Add);
        return (nums.Length - distinct.Count + 2) / 3;
    }
}