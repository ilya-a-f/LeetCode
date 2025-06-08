public class Solution
{
    public string MakeFancyString(string s)
    {
        var result = new StringBuilder();
        var counter = 0;
        var prev = '\0';

        foreach (var c in s)
        {
            if (prev != (prev = c))
                counter = 0;

            if (++counter <= 2)
                result.Append(c);
        }

        return result.ToString();
    }
}