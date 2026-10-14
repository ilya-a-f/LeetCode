public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var sIndex = 0;
        var tIndex = 0;
        var distance = 0;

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

            if (distance > 0)
                break;

            distance++;
            tIndex += s.Length <= t.Length ? 1 : 0;
            sIndex += s.Length >= t.Length ? 1 : 0;
        }

        return distance == 1 && sIndex == s.Length && tIndex == t.Length;
    }
}