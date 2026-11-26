public class Solution
{
    public int MinSetSize(int[] arr, int size = 0) => arr
        .CountBy(num => num)
        .Select(kv => kv.Value)
        .OrderDescending()
        .TakeWhile(val => 2 * (size += val) < arr.Length)
        .Count() + 1;
}