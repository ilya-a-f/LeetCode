public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        return arr
            .CountBy(el => el)
            .OrderByDescending(kv => kv.Value)
            .TakeWhile(kv => size < arr.Length)
            .Select(kv => size += 2 * kv.Value)
            .Count();
    }
}