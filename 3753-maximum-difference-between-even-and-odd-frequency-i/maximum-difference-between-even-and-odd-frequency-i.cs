public class Solution
{
    public int MaxDifference(string s)
    {
        var maxOdd = int.MinValue;
        var minEven = int.MaxValue;
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
        {
            dict[c] = dict.GetValueOrDefault(c) + 1;
        }

        foreach (var freq in dict.Values)
        {
            if (int.IsOddInteger(freq))
                maxOdd = Math.Max(maxOdd, freq);
            
            if (int.IsEvenInteger(freq))
                minEven = Math.Min(minEven, freq);
        }

        return maxOdd - minEven;
    }
}