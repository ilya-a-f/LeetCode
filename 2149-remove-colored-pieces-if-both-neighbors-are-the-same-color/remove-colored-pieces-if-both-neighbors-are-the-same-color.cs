public class Solution
{
    public bool WinnerOfGame(string colors)
    {
        var a = 0;
        var b = 0;

        for (var i = 1; i < colors.Length - 1; i++)
        {
            a += IsAllowed(i, 'A') ? 1 : 0;
            b += IsAllowed(i, 'B') ? 1 : 0;
        }

        return a > b;

        bool IsAllowed(int i, char c) =>
            colors[i - 1] == c &&
            colors[i + 0] == c &&
            colors[i + 1] == c;
    }
}