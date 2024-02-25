public class Solution {
    public int[] SmallerNumbersThanCurrent(int[] nums) => nums
        .Select(num => nums.Count(n => n < num))
        .ToArray();
}