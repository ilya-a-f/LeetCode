public class Solution
{
    public bool IsDecomposable(string s)
    {
        var found2 = false;

        for (var i = 0; i < s.Length;)
        {
            if (Equals3(i))
                i += 3;
            else if (!found2 && (found2 = Equals2(i)))
                i += 2;
            else
                return false;
        }

        return found2;

        bool Equals2(int i) =>
            i + 1 < s.Length && s[i] == s[i + 1];

        bool Equals3(int i) =>
            i + 1 < s.Length && s[i] == s[i + 1] &&
            i + 2 < s.Length && s[i] == s[i + 2];
    }
}