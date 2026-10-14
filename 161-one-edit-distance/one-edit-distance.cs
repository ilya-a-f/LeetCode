public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        int i = 0, j = 0;
        var oneEdit = false;

        for (; i < s.Length || j < t.Length; i++, j++)
        {
            if (i < s.Length && j < t.Length && s[i] == t[j])
                continue;

            if (oneEdit)
                return false;
            else
                oneEdit = true;

            i -= s.Length < t.Length ? 1 : 0;
            j -= s.Length > t.Length ? 1 : 0;
        }

        return oneEdit;
    }
}