public class Solution
{
    public int[] ShortestToChar(string s, char c)
    {
        var dl = s.Length;
        var dr = s.Length;
        var sl = s.Select(ch => ch == c ? dl = 0 : dl += 1);
        var sr = s.Reverse().Select(ch => ch == c ? dr = 0 : dr += 1);
        return [..sr.Reverse().Zip(sl).Select(d => Math.Min(d.First, d.Second))];
    }
}