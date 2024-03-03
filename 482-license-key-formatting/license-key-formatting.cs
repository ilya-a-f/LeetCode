public class Solution
{
    public string LicenseKeyFormatting(string s, int k)
    {
        var str = from c in s where c != '-' select char.ToUpper(c);
        var buf = new StringBuilder();
        var len = str.Count();
        var cnt = 0;

        foreach (var chr in str)
        {
            if (cnt != 0 && (len - cnt) % k == 0)
            {
                buf.Append('-');
            }

            buf.Append(chr);
            cnt += 1;
        }

        return buf.ToString();
    }
}