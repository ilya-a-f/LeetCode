public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var distance = 0;
        int i = 0, j = 0;

        while (i < s.Length && j < t.Length)
        {
            if (s[i++] == t[j++])
                continue;

            if (s.Length < t.Length) i--;
            if (s.Length > t.Length) j--;
            distance++;
        }

        distance += s.Length - i;
        distance += t.Length - j;
        return distance == 1;
    }
}