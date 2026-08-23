public class Solution
{
    public bool SumGame(string num)
    {
        var cache = new Dictionary<(bool, int, int, int), bool>();
        var (quesR, sumR) = Scan(num.AsSpan(num.Length / 2));
        var (quesL, sumL) = Scan(num.AsSpan(0, num.Length / 2));
        var pairs = Math.Min(quesR, quesL);
        return CanWin(isAlice: true, sumL - sumR, quesL - pairs, quesR - pairs);

        bool CanWin(bool isAlice, int diff, int quesL, int quesR)
        {
            if (quesL == 0 && quesR == 0)
                return isAlice && diff != 0;

            if (quesL == 1 && quesR == 0)
               return !isAlice && -9 <= diff && diff <= 0 || isAlice;

            if (quesL == 0 && quesR == 1)
               return !isAlice && 0 <= diff && diff <= 9 || isAlice;

            var key = (isAlice, diff, quesL, quesR);
            if (cache.TryGetValue(key, out var result))
                return result;

            if (quesL != 0 && !CanWin(!isAlice, diff + 0, quesL - 1, quesR))
                return cache[key] = true;

            if (quesL != 0 && !CanWin(!isAlice, diff + 9, quesL - 1, quesR))
                return cache[key] = true;

            if (quesR != 0 && !CanWin(!isAlice, diff - 0, quesL, quesR - 1))
                return cache[key] = true;

            if (quesR != 0 && !CanWin(!isAlice, diff - 9, quesL, quesR - 1))
                return cache[key] = true;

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