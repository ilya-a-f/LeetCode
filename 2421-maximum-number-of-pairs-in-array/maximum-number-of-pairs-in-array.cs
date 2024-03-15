public class Solution
{
    public int[] NumberOfPairs(int[] nums) => nums
        .GroupBy(num => num, (_, gr) => gr.Count())
        .Aggregate(new int[2], (agg, cnt) => [agg[0] + cnt / 2, agg[1] + cnt % 2]);
}