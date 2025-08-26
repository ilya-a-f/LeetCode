public class Solution
{
    public string FilterCharacters(string s, int k)
    {
        var result = new StringBuilder();
        var freq = new Dictionary<char, int>();

        foreach (var c in s)
        {
            freq.TryAdd(c, 0);
            freq[c] += 1;
        }

        foreach (var c in s)
        {
            if (freq[c] < k)
                result.Append(c);
        }

        return result.ToString();
    }
}