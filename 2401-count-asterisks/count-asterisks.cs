public class Solution
{
    public int CountAsterisks(string s) => s
        .Aggregate((between: false, total: 0),
            (a, c) => (c, a.between) switch
            {
                ('|', var between) => (!between, a.total),
                ('*', false) => (false, a.total + 1),
                ('*', true) => (true, a.total),
                _ => a,
            }).total;
}