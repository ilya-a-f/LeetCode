public class Solution
{
    public int TotalHammingDistance(int[] nums)
    {
        var result =
            from i in Enumerable.Range(0, sizeof(int) * 8)
            let sum = nums.Sum(num => num >> i & 1)
            select sum * (nums.Length - sum);

        return result.Sum();
    }
}