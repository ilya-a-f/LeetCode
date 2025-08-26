public class Solution
{
    public string FilterCharacters(string s, int k)
    {
        var result = new StringBuilder();
        Span<int> freq = stackalloc int['z' + 1];

        foreach (var c in s)
            freq[c] += 1;

        foreach (var c in s)
            if (freq[c] < k)
                result.Append(c);

        return result.ToString();
    }
}