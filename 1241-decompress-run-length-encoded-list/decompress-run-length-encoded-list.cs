public class Solution
{
    public int[] DecompressRLElist(int[] nums)
    {
        var result =
            from i in Enumerable.Range(0, nums.Length / 2)
            let val = nums[2 * i + 1]
            let freq = nums[2 * i]
            from num in Enumerable.Repeat(val, freq)
            select num;

        return result.ToArray();
    }
}