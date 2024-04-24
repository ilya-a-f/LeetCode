public class Solution
{
    public int[] ShortestToChar(string s, char c)
    {
        var result = new int[s.Length];
        Array.Fill(result, s.Length);

        var dl = s.Length;
        var dr = s.Length;

        for (int i = 0; i < s.Length; i++)
        {
            var j = s.Length - i - 1;
            result[i] = Math.Min(result[i], s[i] == c ? dl = 0 : dl += 1);
            result[j] = Math.Min(result[j], s[j] == c ? dr = 0 : dr += 1);
        }

        return result;
    }
}