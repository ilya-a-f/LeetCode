public class Solution
{
    public int[] ShortestToChar(string s, char c)
    {
        var len = s.Length;
        var result = new int[len];
        Array.Fill(result, 100_000);

        var distanceL = 100_000;
        var distanceR = 100_000;

        for (var i = 0; i < s.Length; i++)
        {
            result[i       ] = Math.Min(result[i],        s[i       ] == c ? distanceL = 0 : distanceL += 1);
            result[^(i + 1)] = Math.Min(result[^(i + 1)], s[^(i + 1)] == c ? distanceR = 0 : distanceR += 1);
        }

        return result;
    }
}