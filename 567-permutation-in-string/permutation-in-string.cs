public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        Span<int> freq = stackalloc int['z' + 1];

        foreach (var c in s1)
            freq[c] += 1;

        for (var i = 0; i < s2.Length; i++)
        {
            freq[s2[i]] -= 1;

            if (i - s1.Length >= 0)
                freq[s2[i - s1.Length]] += 1;

            if (i + 1 >= s1.Length && !freq.ContainsAnyExcept(0))
                return true;
        }

        return false;
    }
}