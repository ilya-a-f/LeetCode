public class Solution
{
    public int MinSteps(string s, string t)
    {
        var result = 0;
        Span<int> freq = stackalloc int['z' + 1];

        for (var i = 0; i < s.Length; i++)
        {
            if (++freq[s[i]] > 0)
                result += 1;

            if (freq[t[i]]-- > 0)
                result -= 1;
        }

        return result;
    }
}