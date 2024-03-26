public class Solution
{
    public int CountAsterisks(string s) => s
        .Aggregate((between: false, total: 0),
            (a, c) => (a.between, c) switch
            {
                (var between, '|') => (!between, a.total),
                (between: false, '*') => (false, a.total + 1),
                _ => a,
            }).total;
}