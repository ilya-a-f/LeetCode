public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var count = 0;
        var freq = arr.CountBy(a => a).ToDictionary();

        return freq.Values
            .OrderDescending()
            .TakeWhile(val => (count += val) < arr.Length / 2)
            .Count() + 1;
        
    }
}