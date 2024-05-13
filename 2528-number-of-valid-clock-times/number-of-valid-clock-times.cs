public class Solution
{
    public int CountTime(string time) => time
        .Select((chr, i) => (i, chr) switch
        {
            (0, '?') when time[1] == '?' => 24,
            (0, '?') when time[1] != '?' => time[1] <= '3' ? 3 : 2,
            (1, '?') when time[0] != '?' => time[0] < '2' ? 10 : 4,
            (3, '?') => 6,
            (4, '?') => 10,
            _        => 1,
        })
        .Aggregate((a, b) => a * b);
}