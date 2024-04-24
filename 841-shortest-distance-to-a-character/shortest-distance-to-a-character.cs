public class Solution
{
    int distL = 1_000_000;
    int distR = 1_000_000;

    public int[] ShortestToChar(string s, char c)
    {
        var l = s.Select(ch => ch == c ? distL = 0 : distL += 1);
        var r = s.Reverse().Select(ch => ch == c ? distR = 0 : distR += 1);
        return [..r.Reverse().Zip(l).Select(d => Math.Min(d.First, d.Second))];
    }
}