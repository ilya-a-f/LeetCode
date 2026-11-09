public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var skipF = MarkSkipped(0, s.Length - 1, +1, -1);
        var skipB = MarkSkipped(s.Length - 1, 0, -1, +1);
        var result = new StringBuilder();

        // result
        for (var i = 0; i < s.Length; i++)
        {
            if (!skipF[i] && !skipB[i])
            {
                result.Append(s[i]);
            }
        }

        return result.ToString();

        BitArray MarkSkipped(int from, int to, int open, int close)
        {
            var skip = new BitArray(s.Length);
            var step = to > from ? +1 : -1;
            var balance = 0;

            for (var i = from; i != to + step; i += step)
            {
                balance += s[i] switch
                {
                    '(' => open,
                    ')' => close,
                    _  =>  0,
                };

                if (balance < 0)
                {
                    balance = 0;
                    skip[i] = true;
                }
            }

            return skip;
        }
    }
}