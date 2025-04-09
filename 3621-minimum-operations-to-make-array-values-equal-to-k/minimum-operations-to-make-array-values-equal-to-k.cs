public class Solution
{
    public int MinOperations(int[] nums, int k) =>
        nums.Min() >= k ? nums.Except([k]).Count() : -1;
}