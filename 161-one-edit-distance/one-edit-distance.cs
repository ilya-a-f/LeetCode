public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var sIndex = 0;
        var tIndex = 0;
        var oneEdit = false;

        while (sIndex < s.Length || tIndex < t.Length)
        {
            if (sIndex < s.Length &&
                tIndex < t.Length &&
                s[sIndex] == t[tIndex])
            {
                sIndex++;
                tIndex++;
                continue;
            }

            if (oneEdit)
                break;

            oneEdit = true;
            tIndex += s.Length <= t.Length ? 1 : 0;
            sIndex += s.Length >= t.Length ? 1 : 0;
        }

        return oneEdit && sIndex == s.Length && tIndex == t.Length;
    }
}