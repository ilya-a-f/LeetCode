public class Solution
{
    int distL = 1_000_000;
    int distR = 1_000_000;

    public int[] ShortestToChar(string s, char c)
    {
        int[] dl = [..s.Select(ch => ch == c ? distL = 0 : distL += 1)];
        int[] dr = [..s.Reverse().Select(ch => ch == c ? distR = 0 : distR += 1)];
        return [..dr.Reverse().Zip(dl).Select(d => Math.Min(d.First, d.Second))];
    }
}