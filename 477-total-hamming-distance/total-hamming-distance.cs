public class Solution
{
    public int TotalHammingDistance(int[] nums)
    {
        var result =
            from i in Enumerable.Range(0, sizeof(int) * 8)
            let ones = nums.Count(num => (num >> i & 1) == 1)
            let zeros = nums.Count(num => (num >> i & 1) == 0)
            select ones * zeros;

        return result.Sum();
    }
}