public class Solution
{
    int counter = 0;
   
    public int FindLengthOfLCIS(int[] nums) => nums
        .Zip(nums.Prepend(int.MinValue), (a, b) => a > b)
        .Max(inc => inc ? counter += 1 : counter = 1);
}