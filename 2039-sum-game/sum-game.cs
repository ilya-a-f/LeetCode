public class Solution
{
    public bool SumGame(string num)
    {
        var cache = new Dictionary<(bool, int, int, int), bool>();
        var (quesR, sumR) = Scan(num.AsSpan(num.Length / 2));
        var (quesL, sumL) = Scan(num.AsSpan(0, num.Length / 2));
        var pairs = Math.Min(quesR, quesL);
        return CanWin(true, sumL - sumR, quesL - pairs, quesR - pairs);

        bool CanWin(bool isAlice, int diff, int quesL, int quesR)
        {
            if (quesL == 0 && quesR == 0)
                return isAlice && diff != 0 || !isAlice && diff == 0;

            var key = (isAlice, diff, quesL, quesR);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i <= 9; i++)
            {
                if (quesL != 0 && !CanWin(!isAlice, diff + i, quesL - 1, quesR))
                    return cache[key] = true;

                if (quesR != 0 && !CanWin(!isAlice, diff - i, quesL, quesR - 1))
                    return cache[key] = true;
            }

            return cache[key] = false;
        }

        (int Questions, int DigitsSum) Scan(ReadOnlySpan<char> span)
        {
            var questions = 0;
            var digitsSum = 0;

            foreach (var chr in span)
            {
                if (chr == '?')
                    questions++;
                else
                    digitsSum += chr - '0';
            }

            return (questions, digitsSum);
        }
    }
}