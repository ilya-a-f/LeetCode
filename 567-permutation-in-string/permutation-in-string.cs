public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        var letters = 0;
        var freq = new int['z' + 1];

        foreach (var c in s1)
        {
            letters |= 1 << c;
            freq[c]++;
        }

        var matched = 0;

        for (int i = 0, j = i - s1.Length; i < s2.Length; i++, j++)
        {
            if ((letters >> s2[i] & 1) != 0 && freq[s2[i]]-- > 0)
                matched += 1;

            if (j >= 0 && (letters >> s2[j] & 1) != 0 && ++freq[s2[j]] > 0)
                matched -= 1;

            if (i + 1 >= s1.Length && matched == s1.Length)
                return true;
        }

        return false;
    }
}