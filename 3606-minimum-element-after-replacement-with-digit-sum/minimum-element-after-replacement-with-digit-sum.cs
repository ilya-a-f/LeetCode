public class Solution
{
    public int MinElement(int[] nums) =>
        nums.Min(num => num.ToString().Sum(c => c - '0'));
}