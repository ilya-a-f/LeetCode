public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        return arr
            .CountBy(el => el)
            .Select(kv => kv.Value)
            .OrderDescending()
            .TakeWhile(f => (size += f) < arr.Length / 2 + f)
            .Count();
    }
}