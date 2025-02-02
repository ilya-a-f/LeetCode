public class Solution {
    public int[] ArrayChange(int[] nums, int[][] operations) {
        foreach(var op in operations){
            var index = Array.IndexOf(nums, op[0]);
            nums[index] = op[1];
        }
        return nums;
    }
}