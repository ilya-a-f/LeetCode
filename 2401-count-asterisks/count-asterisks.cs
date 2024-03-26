public class Solution
{
    public int CountAsterisks(string s) => s
        .Aggregate((count: true, total: 0), (a, c) => (c, a.count) switch
        {
            ('|', true) => (false, a.total),
            ('|', false) => (true, a.total),
            ('*', true) => (true, a.total + 1),
            ('*', false) => (false, a.total),
            _ => a,
        }).total;
}