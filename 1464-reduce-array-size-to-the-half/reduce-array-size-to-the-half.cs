public class Solution
{
    public int MinSetSize(int[] arr, int size = 0) => arr
        .CountBy(num => num)
        .Select(kv => kv.Value)
        .OrderDescending()
        .Count(val => (size += val) < arr.Length / 2) + 1;
}