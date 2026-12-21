public class Solution
{
    public bool WinnerOfGame(string colors)
    {
        var a = 0;
        var b = 0;
        var c = colors;

        for (var i = 1; i < colors.Length - 1; i++)
        {
            a += c[i] == 'A' && c[i - 1] == 'A' && c[i + 1] == 'A' ? 1 : 0;
            b += c[i] == 'B' && c[i - 1] == 'B' && c[i + 1] == 'B' ? 1 : 0;
        }

        return a > b;
    }
}