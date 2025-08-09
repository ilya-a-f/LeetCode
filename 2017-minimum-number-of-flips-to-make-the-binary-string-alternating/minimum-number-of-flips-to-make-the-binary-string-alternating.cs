public class Solution
{
    public int MinFlips(string s)
    {
        var flips1 = GetFlips(next: '0');
        var flips2 = GetFlips(next: '1');
        return Math.Min(flips1, flips2);

        int GetFlips(char next)
        {
            var flips = 0;
            var result = int.MaxValue;

            for (var i = 0; i < s.Length * 2; i++)
            {
                if (s[i % s.Length] != next)
                    flips += 1;

                if (i - s.Length >= 0)
                {
                    flips -= s[i - s.Length] == next ? s.Length & 1 : 0;
                    //flips -= s[i - s.Length] == next ? 0 : 1 - s.Length & 1;
                }

                if (i - s.Length + 1 >= 0)
                    result = Math.Min(result, flips);

                next = next == '0' ? '1' : '0';
            }

            return result;
        }
    }
}