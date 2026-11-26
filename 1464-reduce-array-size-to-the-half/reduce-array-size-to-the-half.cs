public class Solution
{
    public int MinSetSize(int[] arr, int size = 0) => arr
        .CountBy(num => num)
        .OrderByDescending(kv => kv.Value)
        .TakeWhile(kv => 2 * (size += kv.Value) < arr.Length)
        .Count() + 1;
}