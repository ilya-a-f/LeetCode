public class Solution
{
    public string FindLatestTime(string s) =>
        string.Concat(s.Select((c, i) => (i, c) switch
        {
            (0, '?') => s[1] <= '1' || s[1] == '?' ? '1' : '0',
            (1, '?') => s[0] == '0' ? '9' : '1',
            (2, ':') => ':',
            (3, '?') => '5',
            (4, '?') => '9',
            _ => c,
        }));
}