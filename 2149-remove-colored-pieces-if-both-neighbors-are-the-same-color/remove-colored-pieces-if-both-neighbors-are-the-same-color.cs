public class Solution
{
    public bool WinnerOfGame(string colors)
    {
        var balance = 0;

        for (var i = 1; i < colors.Length - 1; i++)
        {
            balance += IsAllowed(i, 'A') ? +1 : 0;
            balance += IsAllowed(i, 'B') ? -1 : 0;
        }

        return balance > 0;

        bool IsAllowed(int i, char c) =>
            colors[i - 1] == c &&
            colors[i + 0] == c &&
            colors[i + 1] == c;
    }
}