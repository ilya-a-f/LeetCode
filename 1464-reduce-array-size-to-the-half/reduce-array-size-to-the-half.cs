public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        var half = arr.Length / 2;

        return arr.CountBy(a => a)
            .Select(kv => kv.Value)
            .OrderDescending()
            .TakeWhile(val => (size += val) < half)
            .Count() + 1;
    }
}