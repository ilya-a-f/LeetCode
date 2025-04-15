public class Solution
{
    public int MaxDifference(string s)
    {
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
            dict[c] = dict.GetValueOrDefault(c) + 1;

        var max = dict.Values.Where(int.IsOddInteger).Max();
        var min = dict.Values.Where(int.IsEvenInteger).Min();
        return max - min;
    }
}