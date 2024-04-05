public class Solution
{
    public string MakeGood(string s) =>
        s.Aggregate(string.Empty, (a, c) => a.Length == 0 ||
                char.IsUpper(a[^1]) == char.IsUpper(c) ||
                char.ToUpper(a[^1]) != char.ToUpper(c) ?
                a + c : a[..^1]);
}