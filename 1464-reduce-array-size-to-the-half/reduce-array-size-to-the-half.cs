public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        var half = arr.Length / 2;
        var freq = arr.CountBy(a => a).ToDictionary();

        return freq.Values.OrderDescending()
            .TakeWhile(val => (size += val) < half)
            .Count() + 1;
    }
}