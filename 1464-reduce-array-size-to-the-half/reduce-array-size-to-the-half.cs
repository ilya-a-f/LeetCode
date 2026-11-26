public class Solution
{
    public int MinSetSize(int[] arr)
    {
        var size = 0;
        var result = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in arr)
            freq[num] = freq.GetValueOrDefault(num) + 1;

        foreach (var f in freq.Values.OrderDescending())
        {
            size += f;
            result += 1;
            
            if (size * 2 >= arr.Length)
                break;
        }

        return result;
    }
}