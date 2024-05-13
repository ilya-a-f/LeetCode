public class Solution
{
    public int CountTime(string time)
    {
        var result = (time[0], time[1]) switch
        {
            ('?',    '?') => 24,
            ('?', <= '3') => 3,
            ('?', >= '4') => 2,
            (<= '1', '?') => 10,
            (>= '2', '?') => 4,
                        _ => 1,
        };

        result *= time[3] == '?' ? 6  : 1;
        result *= time[4] == '?' ? 10 : 1;
        return result;
    }
}