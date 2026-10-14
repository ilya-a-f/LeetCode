public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        if (s.Length == 0 || t.Length == 0)
            return s.Length != t.Length;

        var sIndex = 0;
        var tIndex = 0;
        var foundEdit = false;

        while (sIndex < s.Length || tIndex < t.Length)
        {
            var sChar = sIndex < s.Length ? s[sIndex] : '$';
            var tChar = tIndex < t.Length ? t[tIndex] : '$';

            if (sChar == tChar)
            {
                sIndex += 1;
                tIndex += 1;
                continue;
            }

            if (foundEdit)
                break;

            foundEdit = true;
            tIndex += s.Length <= t.Length ? 1 : 0;
            sIndex += s.Length >= t.Length ? 1 : 0;
        }

        Console.WriteLine($"{sIndex}, {tIndex}");
        return foundEdit && sIndex == s.Length && tIndex == t.Length;
    }
}