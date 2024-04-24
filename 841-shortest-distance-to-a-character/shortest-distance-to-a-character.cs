public class Solution
{
    int distL = 1_000_000;
    int distR = 1_000_000;

    public int[] ShortestToChar(string s, char c)
    {
        var dl = s.Select(ch => ch == c ? distL = 0 : distL += 1).ToArray();
        var dr = s.Reverse().Select(ch => ch == c ? distR = 0 : distR += 1).ToArray();
        return [..dr.Reverse().Zip(dl).Select(d => Math.Min(d.First, d.Second))];
    }
}