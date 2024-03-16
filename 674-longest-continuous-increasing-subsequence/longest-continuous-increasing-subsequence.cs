public class Solution
{  
    public int FindLengthOfLCIS(int[] nums) => nums
        .Skip(1)
        .Zip(nums)
        .Aggregate((max: 1, counter: 1), (agg, p) =>
        {
            agg.max = Math.Max(agg.max, p.First > p.Second ? agg.counter += 1 : agg.counter = 1);
            return agg;
        }).max;
            
}