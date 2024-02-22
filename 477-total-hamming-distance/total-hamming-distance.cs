public class Solution
{
    public int TotalHammingDistance(int[] nums)
    {
        var result =
            from i in Enumerable.Range(0, sizeof(int) * 8)
            let ones = nums.Sum(num => num >> i & 1)
            let zeros = nums.Length - ones
            select ones * zeros;

        return result.Sum();
    }
}