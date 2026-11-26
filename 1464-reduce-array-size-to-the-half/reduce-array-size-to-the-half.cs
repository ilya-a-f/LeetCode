public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        return 1 + arr.CountBy(el => el)
            .Select(kv => kv.Value).OrderDescending()
            .TakeWhile(f => 2 * (size += f) < arr.Length).Count();
    }
}