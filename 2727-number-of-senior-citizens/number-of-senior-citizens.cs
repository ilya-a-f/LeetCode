public class Solution
{
    public int CountSeniors(string[] details) =>
        details.Count(d => int.Parse(d[11..13]) > 60);
}