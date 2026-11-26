public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        var half = arr.Length / 2;
        return arr.CountBy(el => el)
            .OrderByDescending(kv => kv.Value)
            .TakeWhile(kv => size < half)
            .Select(kv => size += kv.Value)
            .Count();
    }
}