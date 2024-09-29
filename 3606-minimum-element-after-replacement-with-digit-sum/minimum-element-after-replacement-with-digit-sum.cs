public class Solution
{
    public int MinElement(int[] nums) =>
        nums.Min(n => n.ToString().Sum(c => c - '0'));
}