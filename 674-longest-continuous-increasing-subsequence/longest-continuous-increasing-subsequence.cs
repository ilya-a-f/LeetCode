public class Solution
{  
    public int FindLengthOfLCIS(int[] nums) => nums
        .Skip(1)
        .Zip(nums, (a, b) => a > b)
        .Aggregate((max: 1, counter: 1), (agg, inc) => inc ?
            (Math.Max(agg.max, agg.counter + 1), agg.counter + 1) :
            (agg.max, 1)
        ).max;
}