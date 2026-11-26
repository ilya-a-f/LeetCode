public class Solution
{
    public int MinSetSize(int[] arr, int size = 0) => arr
        .CountBy(a => a)
        .Select(kv => kv.Value)
        .OrderDescending()
        .TakeWhile(val => (size += val) < arr.Length / 2)
        .Count() + 1;
}