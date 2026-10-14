public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var distance = 0;
        int i = 0, j = 0;

        for (; i < s.Length && j < t.Length; i++, j++)
        {
            if (i < s.Length && j < t.Length && s[i] == t[j])
                continue;
            else
                distance++;

            if (s.Length < t.Length) i--;
            if (s.Length > t.Length) j--;
        }

        distance += s.Length - i;
        distance += t.Length - j;
        return distance == 1;
    }
}