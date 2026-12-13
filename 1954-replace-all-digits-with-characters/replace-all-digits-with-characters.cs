public class Solution
{
    public string ReplaceDigits(string s) =>
        string.Create(s.Length, s, (span, s) =>
        {
            s.CopyTo(span);

            for (var i = 1; i < span.Length; i += 2)
                span[i] = Shift(s[i - 1], s[i] - '0');
        });

    static char Shift(char c, int x) => (char)(c + x);
}