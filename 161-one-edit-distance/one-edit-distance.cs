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

        for (int i = 0, j = 0; i < s.Length && j < t.Length; i++, j++)
        {
            if (s[i] == t[j])
                continue;

            if (!foundEdit)
                foundEdit = true;
            else
                return false;

            (i, j) = (s.Length - t.Length) switch
            {
                -1 => (i - 1, j),
                 0 => (i, j),
                +1 => (i, j - 1),
            };
        }

        return true;
    }
}