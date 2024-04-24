public class Solution
{
    const int MaxDistance = 1_000_000;

    public int[] ShortestToChar(string s, char c)
    {
        var result = new int[s.Length];
        Array.Fill(result, MaxDistance);

        var distL = MaxDistance;
        var distR = MaxDistance;

        for (var i = 0; i < s.Length; i++)
        {
            var j = s.Length - i - 1;
            result[i] = Math.Min(result[i], s[i] == c ? distL = 0 : distL += 1);
            result[j] = Math.Min(result[j], s[j] == c ? distR = 0 : distR += 1);
        }

        return result;
    }
}