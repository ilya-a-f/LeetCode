public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        var pairCount = 0;

        for (var i = 0; i < s.Length; i++)
        for (var j = 0; j < t.Length; j++)
        {
            var len = Math.Min(s.Length - i, t.Length - j);
            var hasMismatch = false;

            for (var k = 0; k < len; k++)
            {
                if (s[i + k] == t[j + k])
                {
                    if (hasMismatch)
                        pairCount += 1;
                }
                else if (!hasMismatch)
                {
                    hasMismatch = true;
                    pairCount += 1;
                }
                else
                    break;
            }
        }

        return pairCount;
    }
}
