public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        return arr.CountBy(el => el)
            .Select(kv => kv.Value)
            .OrderDescending()
            .TakeWhile(kv => size < arr.Length)
            .Select(kv => size += kv << 1)
            .Count();
    }
}