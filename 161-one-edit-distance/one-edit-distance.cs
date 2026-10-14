public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        int i = 0, j = 0;
        var distance = 0;

        while (i < s.Length && j < t.Length)
        {
            if (s[i++] != t[j++])
            {
                i += s.Length < t.Length ? -1 : 0;
                j += s.Length > t.Length ? -1 : 0;
                distance++;
            }
        }

        distance += s.Length - i;
        distance += t.Length - j;
        return distance == 1;
    }
}