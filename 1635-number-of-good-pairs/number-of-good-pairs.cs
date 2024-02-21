public class Solution
{
    public int NumIdenticalPairs(int[] nums)
    {
        var result =
            from num in nums
            group num by num into g
            let count = g.Count()
            where count >= 2
            select count * (count - 1) / 2;

        return result.Sum();
    }
}