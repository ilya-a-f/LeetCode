public class Solution
{
    public bool QueryString(string s, int n) =>
    (
        from i in Enumerable.Range(1, n)
        select Convert.ToString(i, 2)
    ).All(s.Contains);
}