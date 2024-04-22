public class Solution
{
    public string MaximumTime(string time) =>
        string.Concat(time.Select((c, i) => (c, i) switch
        {
            ('?', 0) => time[1] <= '3' || time[1] == '?' ? '2' : '1',
            ('?', 1) => time[0] == '0' || time[0] == '1' ? '9' : '3',
            ('?', 3) => '5',
            ('?', 4) => '9',
            (var d, _) => d,
        }));
}