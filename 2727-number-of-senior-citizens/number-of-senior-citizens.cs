public class Solution
{
    public int CountSeniors(string[] details) =>
        details.Count(d => int.Parse(d.AsSpan(11..13)) > 60);
}