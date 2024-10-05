public class Solution
{
    public bool CheckInclusion(string s1, string s2)
    {
        var matched = 0;
        var letters = new HashSet<char>(s1);
        var dict = s1
            .GroupBy(c => c)
            .ToDictionary(gr => gr.Key, gr => gr.Count());

        for (int i = 0, j = i - s1.Length; i < s2.Length; i++, j++)
        {
            if (letters.Contains(s2[i]) && dict[s2[i]]-- > 0)
                matched += 1;

            if (j >= 0 && letters.Contains(s2[j]) && ++dict[s2[j]] > 0)
                matched -= 1;

            if (i + 1 >= s1.Length && matched == s1.Length)
                return true;
        }

        return false;
    }
}