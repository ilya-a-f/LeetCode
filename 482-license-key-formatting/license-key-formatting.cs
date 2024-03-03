public class Solution
{
    public string LicenseKeyFormatting(string s, int k)
    {
        var i = 0;
        var buf = new StringBuilder();
        var len = s.Count(c => c != '-');
        var chars = s.Where(c => c != '-').Select(c => char.ToUpper(c));

        foreach (var c in chars)
        {
            if (i != 0 && (len - i) % k == 0)
            {
                buf.Append('-');
            }

            i++;
            buf.Append(c);
        }

        return buf.ToString();
    }
}