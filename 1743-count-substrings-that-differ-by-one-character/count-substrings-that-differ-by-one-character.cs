public class Solution
{
    public int CountSubstrings(string s, string t)
    {
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        for (var j = 0; j < t.Length; j++)
        {
            var different = 0;
            var sRest = s.Length - i;
            var tRest = t.Length - j;
            var len = Math.Min(sRest, tRest);

            for (var k = 0; k < len; k++)
            {
                if (s[i + k] != t[j + k])
                    different += 1;

                if (different == 1)
                    result += 1;

                if (different > 1)
                    break;
            }
        }

        return result;
    }
}
