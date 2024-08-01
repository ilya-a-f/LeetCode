public class Solution
{
    public int CountSeniors(string[] details) =>
        details.Count(d => d[11] > '6' || d[11] == '6' && d[12] > '0');
}