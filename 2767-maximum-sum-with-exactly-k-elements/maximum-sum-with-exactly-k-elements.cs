public class Solution {
    public int MaximizeSum(int[] nums, int k) => k * (nums.Max() + nums.Max() + k - 1) / 2;
    
}