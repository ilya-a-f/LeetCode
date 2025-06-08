public class Solution
{
    public string MakeFancyString(string s)
    {
        var result = new StringBuilder(s.Length);
        result.Append(s[0]);
        var counter = 1;

        for (var i = 1; i < s.Length; i++)
        {
            if (s[i] != s[i - 1])
                counter = 0;

            if (++counter <= 2)
                result.Append(s[i]);
        }

        return result.ToString();
    }
}