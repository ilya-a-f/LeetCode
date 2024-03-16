public class Solution
{
    int counter = 1;
   
    public int FindLengthOfLCIS(int[] nums) => nums
        .Skip(1)
        .Zip(nums)
        .Aggregate(1, (max, p) =>
            Math.Max(max, p.First > p.Second ? counter += 1 : counter = 1));
}