public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        var matched = 0;
        var dict = s1.GroupBy(chr => chr)
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        for (var i = 0; i < s2.Length; i++)
        {
            var j = i - s1.Length;

            if (dict.ContainsKey(s2[i]) && dict[s2[i]]-- > 0)
                matched += 1;

            if (j >= 0 && dict.ContainsKey(s2[j]) && ++dict[s2[j]] > 0)
                matched -= 1;

            if (i + 1 >= s1.Length && matched == s1.Length)
                return true;
        }

        return false;
    }
}