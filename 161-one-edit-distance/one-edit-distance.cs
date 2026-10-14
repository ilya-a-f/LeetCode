public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        if (Math.Abs(s.Length - t.Length) > 1 ||
            s == t)
            return false;

        if (s.Length == 0 || t.Length == 0)
            return s.Length != t.Length;

        var foundEdit = false;
        var sIndex = 0;
        var tIndex = 0;

        while (sIndex < s.Length && tIndex < t.Length)
        {
            if (s[sIndex] == t[tIndex])
            {
                sIndex += 1;
                tIndex += 1;
                continue;
            }

            if (!foundEdit)
                foundEdit = true;
            else
                return false;

            tIndex += s.Length <= t.Length ? 1 : 0;
            sIndex += s.Length >= t.Length ? 1 : 0;
        }

        return true;
    }
}