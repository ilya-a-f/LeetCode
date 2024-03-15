public class Solution
{
    public int[] NumberOfPairs(int[] nums) => nums
        .GroupBy(num => num, (_, gr) => gr.Count())
        .Aggregate(new int[2], (res, n) =>
        {
            res[0] += n / 2;
            res[1] += n % 2;
            return res;
        });
}