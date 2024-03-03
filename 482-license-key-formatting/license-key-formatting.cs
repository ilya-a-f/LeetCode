public class Solution
{
    public string LicenseKeyFormatting(string s, int k)
    {
        var str = from c in s where c != '-' select char.ToUpper(c);
        var buf = new StringBuilder();
        var len = str.Count();
        var idx = 0;

        foreach (var chr in str)
        {
            if (idx != 0 && (len - idx) % k == 0)
            {
                buf.Append('-');
            }

            idx += 1;
            buf.Append(chr);
        }

        return buf.ToString();
    }
}