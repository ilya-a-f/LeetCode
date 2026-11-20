public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        var result = 0;
        var hasMismatch = false;

        for (var i = 0; i < s.Length; i++, hasMismatch = false)
        for (var j = 0; j < t.Length; j++, hasMismatch = false)
        for (var k = 0; k < Math.Min(s.Length - i, t.Length - j); k++)
        {
            if (s[i + k] == t[j + k])
            {
                if (hasMismatch)
                    result += 1;
            }
            else
            {
                if (hasMismatch)
                    break;

                hasMismatch = true;
                result += 1;
            }
        }

        return result;
    }
}
