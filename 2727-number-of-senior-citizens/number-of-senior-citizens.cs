using static System.StringComparison;

public class Solution
{
    public int CountSeniors(string[] details) =>
        details.Count(d => d.AsSpan(11..13).CompareTo("60", Ordinal) > 0);
}