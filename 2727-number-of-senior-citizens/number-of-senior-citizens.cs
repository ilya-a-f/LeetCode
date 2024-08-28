public class Solution
{
    public int CountSeniors(string[] details) =>
        details.Count(d => d[11..13].CompareTo("60") == 1);
}