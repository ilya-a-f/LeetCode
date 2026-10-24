public class Solution
{
    public int CountMagicalPairs(string s)
    {
        var result = 0;
        var n = s.Length;

        for (var j = 0; j < s.Length - 1; j++)
        {
            var charsL = EnumerateLens(-1, j);
            var charsR = EnumerateLens(+1, j + 1);

            foreach (var (l, r) in charsL.Zip(charsR))
                result += l * r;
        }

        return result;

        IEnumerable<int> EnumerateLens(int step, int i)
        {
            var chars = 1 << s[i];
            i += step;
            var len = 1;

            for (; i >= 0 && i < n; i += step)
            {
                if ((chars & (1 << s[i])) == 0)
                {
                    yield return len;
                    chars |= 1 << s[i];
                    len = 1;
                }
                else
                    len += 1;
            }

            if (len != 0)
                yield return len;
        }
    }
}