public class Solution
{
    HashSet<int> set = new();

    public int MinimumOperations(int[] nums) =>
        (nums.Length - nums.Reverse().TakeWhile(set.Add).Count() + 2) / 3;
}