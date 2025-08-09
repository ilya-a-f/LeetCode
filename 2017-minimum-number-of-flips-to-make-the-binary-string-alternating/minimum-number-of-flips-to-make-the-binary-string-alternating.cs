public class Solution
{
    public int MinFlips(string s)
    {
        var flips1 = GetFlips(next: 0);
        var flips2 = GetFlips(next: 1);
        return Math.Min(flips1, flips2);

        int GetFlips(int next)
        {
            var flips = 0;
            var result = int.MaxValue;

            for (var i = 0; i < s.Length * 2; i++)
            {
                if (s[i % s.Length] != next + '0')
                    flips += 1;

                if (i - s.Length >= 0)
                {
                    if (int.IsOddInteger(s.Length))
                        flips -= s[i - s.Length] == next + '0' ? 1 : 0;
                }

                if (i - s.Length + 1 >= 0)
                    result = Math.Min(result, flips);

                next = 1 - next;
            }

            return result;
        }
    }
}