public class Solution
{
    public bool SumGame(string num)
    {
        var half = num.Length / 2;
        var (quesL, sumL) = Scan(num.AsSpan(0, half));
        var (quesR, sumR) = Scan(num.AsSpan(half, half));
        var cache = new Dictionary<(bool, int, int), bool>();
        return CanWin(isAlice: true, sumL - sumR, quesL - quesR);

        bool CanWin(bool isAlice, int balance, int remaining)
        {
            if (remaining == 0)
            {
                return isAlice && balance != 0
                   || !isAlice && balance == 0;
            }

            var key = (isAlice, balance, remaining);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i <= 9; i++)
            {
                var nextBalance = balance + i * Math.Sign(remaining);
                var nextRemaining = remaining - Math.Sign(remaining);

                if (!CanWin(!isAlice, nextBalance, nextRemaining))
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