public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var si = 0;
        var ti = 0;
        var oneEdit = false;

        for (; si < s.Length || ti < t.Length; si++, ti++)
        {
            if (si == s.Length || ti == t.Length || s[si] != t[ti])
            {
                if (oneEdit)
                    return false;

                oneEdit = true;
                ti += s.Length <= t.Length ? 0 : -1;
                si += s.Length >= t.Length ? 0 : -1;
            }
        }

        return oneEdit && si == s.Length && ti == t.Length;
    }
}