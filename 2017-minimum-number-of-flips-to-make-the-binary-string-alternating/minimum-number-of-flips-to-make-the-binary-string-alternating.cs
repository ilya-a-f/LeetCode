public class Solution
{
    public int MinFlips(string s)
    {
        var flips1 = GetFlips('0', s + s, s.Length);
        var flips2 = GetFlips('1', s + s, s.Length);
        return Math.Min(flips1, flips2);

        int GetFlips(char next, string s, int len)
        {
            var flips = 0;
            var result = int.MaxValue;

            for (var i = 0; i < s.Length; i++)
            {
                if (s[i] != next)
                    flips += 1;

                if (i - len >= 0)
                {
                    if (int.IsOddInteger(len) && s[i - len] == next)
                        flips -= 1;
                    
                    if (int.IsEvenInteger(len) && s[i - len] != next)
                        flips -= 1;
                }

                if (i - len + 1 >= 0)
                    result = Math.Min(result, flips);

                next = (char)('0' + '1' - next);
            }

            return result;
        }
    }
}