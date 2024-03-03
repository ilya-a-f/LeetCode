public class Solution
{
    public string LicenseKeyFormatting(string s, int k)
    {
        var idx = 0;
        var buf = new StringBuilder();
        var len = s.Count(c => c != '-');

        foreach (var c in s)
        {
            if (c == '-')
            {
                continue;
            }

            if (idx != 0 && (len - idx) % k == 0)
            {
                buf.Append('-');
            }

            buf.Append(char.ToUpper(c));
            idx += 1;
        }

        return buf.ToString();
    }
}