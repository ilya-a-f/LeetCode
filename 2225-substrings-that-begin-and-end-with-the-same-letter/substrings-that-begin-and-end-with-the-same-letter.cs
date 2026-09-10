public class Solution
{
    public long NumberOfSubstrings(string s)
    {
        var dict = new Dictionary<char, int>();

        foreach (var c in s)
            dict[c] = dict.GetValueOrDefault(c) + 1;

        long result = s.Length;

        foreach (var count in dict.Values)
            result += 1L * count * (count - 1) / 2;

        return result;
    }
}