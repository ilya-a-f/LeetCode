public class Solution
{
    int counter = 0;
   
    public int FindLengthOfLCIS(int[] nums) => nums
        .Zip(nums.Prepend(int.MinValue))
        .Max(p => p.First > p.Second ? counter += 1 : counter = 1);
}