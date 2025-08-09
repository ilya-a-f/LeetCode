public class Solution
{
    public int MinFlips(string s)
    {
        var flips1 = GetFlips('0');
        var flips2 = GetFlips('1');
        return Math.Min(flips1, flips2);

        int GetFlips(char next)
        {
            var flips = 0;
            var result = int.MaxValue;
            var doubleLen = s.Length * 2;

            for (var i = 0; i < doubleLen; i++)
            {
                if (s[i % s.Length] != next)
                    flips += 1;

                if (i - s.Length >= 0)
                {
                    if (int.IsOddInteger(s.Length) && s[i - s.Length] == next)
                        flips -= 1;
                    
                    if (int.IsEvenInteger(s.Length) && s[i - s.Length] != next)
                        flips -= 1;
                }

                if (i - s.Length + 1 >= 0)
                    result = Math.Min(result, flips);

                next = (char)('0' + '1' - next);
            }

            return result;
        }
    }
}