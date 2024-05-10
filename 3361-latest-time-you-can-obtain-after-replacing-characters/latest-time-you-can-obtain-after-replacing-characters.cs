public class Solution
{
    public string FindLatestTime(string s) =>
        string.Concat(s.Select((chr, i) => (i, chr) switch
        {
            (0, '?') => "?01".Contains(s[1]) ? '1' : '0',
            (1, '?') =>   "0".Contains(s[0]) ? '9' : '1',
            (3, '?') => '5',
            (4, '?') => '9',
            _        => chr,
        }));
}