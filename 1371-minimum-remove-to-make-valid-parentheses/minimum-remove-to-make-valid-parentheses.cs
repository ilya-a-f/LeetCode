public class Solution
{
    public string MinRemoveToMakeValid(string s)
    {
        var result = new StringBuilder();
        var skip = new BitArray(s.Length);
        MarkSkipped(0, s.Length - 1, +1, -1);
        MarkSkipped(s.Length - 1, 0, -1, +1);

        for (var i = 0; i < s.Length; i++)
        {
            if (!skip[i])
                result.Append(s[i]);
        }

        return result.ToString();

        BitArray MarkSkipped(int from, int to, int deltaO, int deltaC)
        {
            var balance = 0;
            var step = to > from ? +1 : -1;

            for (var i = from; i != to + step; i += step)
            {
                balance += s[i] switch
                {
                    '(' => deltaO,
                    ')' => deltaC,
                     _  => 0,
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