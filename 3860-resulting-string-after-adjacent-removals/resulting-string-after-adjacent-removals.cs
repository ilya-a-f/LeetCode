public class Solution
{
    public string ResultingString(string s)
    {
        var result = new StringBuilder();

        foreach (var c in s)
        {
            var prev = (c - 'a' + 25) % 26 + 'a';
            var next = (c - 'a' + 27) % 26 + 'a';
            var peek = result.Length > 0 ? result[^1] : '\0';

            if (peek == prev || peek == next)
                result.Length -= 1;
            else
                result.Append(c);
        }

        return result.ToString();
    }
}