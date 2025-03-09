public class Solution
{
    public int NumKLenSubstrNoRepeats(string s, int k)
    {
        var result = 0;
        var freq = new Dictionary<char, int>();
        freq.EnsureCapacity('z' - 'a' + 1);

        for (var i = 0; i < s.Length; i++)
        {
            // expand
            if (!freq.TryAdd(s[i], 1))
                freq[s[i]] += 1;

            // shrink
            if (i - k >= 0 && --freq[s[i - k]] == 0)
                freq.Remove(s[i - k]);

            // count
            if (i + 1 >= k && freq.Count == k)
                result += 1;
        }

        return result;
    }
}