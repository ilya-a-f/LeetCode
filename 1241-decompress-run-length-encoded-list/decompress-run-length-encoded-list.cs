public class Solution
{
    public int[] DecompressRLElist(int[] nums)
    {
        var result =
            from chunk in nums.Chunk(2)
            let freq = chunk[0]
            let val = chunk[1]
            from num in Enumerable.Repeat(val, freq)
            select num;

        return result.ToArray();
    }
}