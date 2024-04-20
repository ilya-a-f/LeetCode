public class Solution
{
    public string ReplaceDigits(string s)
    {
        var a = s.ToCharArray();

        for (var i = 0; i < a.Length; i++)
            if (int.IsOddInteger(i))
                a[i] = Shift(a[i - 1], a[i] - '0');

        return new string(a);
    }

    public char Shift(char c, int x) => (char)(c + x);
}