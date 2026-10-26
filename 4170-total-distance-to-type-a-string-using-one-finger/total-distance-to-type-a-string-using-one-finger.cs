public class Solution
{
    static string[] keyboard = ["qwertyuiop", "asdfghjkl", "zxcvbnm"];

    static Dictionary<char, (int, int)> keys = InitKeys();

    static Dictionary<char, (int, int)> InitKeys()
    {
        var keys = new Dictionary<char, (int, int)>();

        for (var r = 0; r < keyboard.Length; r++)
        for (var c = 0; c < keyboard[r].Length; c++)
            keys.Add(keyboard[r][c], (r, c));

        return keys;
    }

    public int TotalDistance(string s)
    {
        var distance = 0;
        var (r1, c1) = keys['a'];

        foreach (var c in s)
        {
            var (r2, c2) = keys[c];
            distance += Math.Abs(r2 - r1);
            distance += Math.Abs(c2 - c1);
            (r1, c1) = (r2, c2);
        }

        return distance;
    }
}