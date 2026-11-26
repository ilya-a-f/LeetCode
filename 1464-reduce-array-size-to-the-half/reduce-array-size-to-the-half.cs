public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        return 1 + arr.CountBy(el => el)
            .OrderByDescending(kv => kv.Value)
            .TakeWhile(kv => 2 * (size += kv.Value) < arr.Length)
            .Count();
    }
}