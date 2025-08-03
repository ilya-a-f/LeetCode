public class Solution
{
    public bool QueryString(string s, int n) =>
        Enumerable.Range(1, n).All(i => s.Contains(Convert.ToString(i, 2)));
}