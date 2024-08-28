public class Solution
{
    public int CountSeniors(string[] details) =>
        details.Count(d => string.CompareOrdinal(d[11..13], "60") > 0);
}