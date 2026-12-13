public class Solution
{
    public string ReplaceDigits(string s)
    {
        return string.Create(s.Length, s, (span, s) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                if (int.IsEvenInteger(i))
                    span[i] = s[i];
                else if (int.IsOddInteger(i))
                    span[i] = Shift(s[i - 1], s[i]);
            }
        });

        static char Shift(char c, char x) => (char)(c + x - '0');
    }
}