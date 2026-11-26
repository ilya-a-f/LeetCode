public class Solution
{
    public int MinSetSize(int[] arr, int size = 0) => arr
        .GroupBy(a => a)
        .Select(gr => gr.Count())
        .OrderDescending()
        .TakeWhile(val => (size += val) < arr.Length / 2)
        .Count() + 1;
}