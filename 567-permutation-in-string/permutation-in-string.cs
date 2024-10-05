public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        Span<int> freq1 = new int['z' + 1];
        Span<int> freq2 = new int['z' + 1];

        foreach (var c in s1)
            freq1[c]++;

        var letters = freq1.Length - freq1.Count(0);

        for (var i = 0; i < s2.Length; i++)
        {
            if (++freq2[s2[i]] == freq1[s2[i]])
                letters -= 1;

            if (i - s1.Length >= 0 &&
                s2[i - s1.Length] is char c &&
                freq2[c]-- == freq1[c])
                letters += 1;

            if (i + 1 >= s1.Length && letters == 0)
                return true;
        }

        return false;
    }
}