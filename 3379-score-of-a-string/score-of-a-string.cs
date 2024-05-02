public class Solution
{
    public int ScoreOfString(string s) =>
        s.Skip(1).Zip(s).Sum(p => Math.Abs(p.First - p.Second));
}