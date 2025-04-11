public class Solution
{
    public int ReverseDegree(string s) =>
        s.Select((c, i) => ('z' - c + 1) * (i + 1)).Sum();
}