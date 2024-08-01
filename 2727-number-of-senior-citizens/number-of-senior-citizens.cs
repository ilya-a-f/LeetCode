public class Solution
{
    public int CountSeniors(string[] details) => details.Count(d =>
        int.TryParse(d.AsSpan(11..13), out var age) && age > 60);
}