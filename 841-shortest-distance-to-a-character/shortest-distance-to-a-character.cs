public class Solution
{
    public int[] ShortestToChar(string s, char c)
    {
        var result = new int[s.Length];
        Array.Fill(result, 100_000);

        var distanceL = 100_000;
        for (var i = 0; i < s.Length; i++)
            result[i] = Math.Min(result[i], (s[i] == c) ? distanceL = 0 : distanceL += 1);

        var distanceR = 100_000;
        for (var i = s.Length - 1; i >= 0; i--)
            result[i] = Math.Min(result[i], (s[i] == c) ? distanceR = 0 : distanceR += 1);

        return result;
    }
}