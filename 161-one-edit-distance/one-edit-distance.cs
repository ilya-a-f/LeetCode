public class Solution
{
    public bool IsOneEditDistance(string s, string t)
    {
        var isOneEditDistance = false;

        for (int i = 0, j = 0; i < s.Length || j < t.Length; i++, j++)
        {
            if (i < s.Length && j < t.Length && s[i] == t[j])
                continue;

            if ((isOneEditDistance ^= true) != true)
                break;

            if (s.Length < t.Length)
                i--;

            if (s.Length > t.Length)
                j--;
        }

        return isOneEditDistance;
    }
}