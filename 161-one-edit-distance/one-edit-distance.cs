public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var isOneEditDistance = false;

        for (int i = 0, j = 0; i < s.Length || j < t.Length; i++, j++)
        {
            if (i < s.Length && j < t.Length && s[i] == t[j])
                continue;

            if (isOneEditDistance == false)
                isOneEditDistance = true;
            else
                return false;

            i -= s.Length < t.Length ? 1 : 0;
            j -= s.Length > t.Length ? 1 : 0;
        }

        return isOneEditDistance;
    }
}