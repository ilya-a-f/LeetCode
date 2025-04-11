public class Solution
{
    public int ReverseDegree(string s) =>
        s.Select((c, i) => ('z' + 1 - c) * (i + 1)).Sum();
}