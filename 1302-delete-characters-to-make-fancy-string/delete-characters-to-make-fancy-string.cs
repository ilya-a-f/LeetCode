public class Solution
{
    public string MakeFancyString(string s)
    {
        var result = new StringBuilder();
        var counter = 0;
        var prev = '\0';

        foreach (var c in s)
        {
            if (c != prev)
                counter = 0;

            if (++counter <= 2)
                result.Append(c);

            prev = c;
        }

        return result.ToString();
    }
}