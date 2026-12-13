public class Solution
{
    public string ReplaceDigits(string s)
    {
        var a = s.ToCharArray();

        for (var i = 1; i < a.Length; i += 2)
            a[i] = Shift(a[i - 1], a[i] - '0');

        return new string(a);

        char Shift(char c, int x) => (char)(c + x);
    }
}