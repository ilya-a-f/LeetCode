public class Solution
{
    int index = 0;
    string s = "";

    public int FindKthNumber(int n, int k)
    {
        var result = int.MinValue;
        var digits = (int)Math.Log10(n) + 1;
        s = n.ToString();

        for (var i = 1; i <= 9; i++)
            if (TrySearch(i.ToString(), digits))
                break;

        return result;

        bool TrySearch(string cur, int digits)
        {
            if (!s.StartsWith(cur))
            {
                var foundLimit = string.CompareOrdinal(cur, s) > 0;
                var skip = Skip(digits - (foundLimit ? 1 : 0));

                if (k > index + skip)
                {
                    index += skip;
                    return false;
                }
            }
            
            index += 1;

            if (index == k)
            {
                result = int.Parse(cur);
                return true;
            }

            for (var i = 0; i <= 9; i++)
            {
                if (TrySearch(cur + i, digits - 1))
                    return true;
            }

            return false;
        }

        int Skip(int digits)
        {
            return (int)((Math.Pow(10d, digits) - 1) / 9);
        }
    }
}