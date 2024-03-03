public class Solution
{
    public string LicenseKeyFormatting(string s, int k)
    {
        var cnt = 0;
        var buf = new StringBuilder();
        var str = s.ToUpper().Replace("-", "");

        foreach (var chr in str)
        {
            if (cnt != 0 && (str.Length - cnt) % k == 0)
            {
                buf.Append('-');
            }

            buf.Append(chr);
            cnt += 1;
        }

        return buf.ToString();
    }
}