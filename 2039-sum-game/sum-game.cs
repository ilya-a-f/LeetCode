public class Solution
{
    public bool SumGame(string num)
    {
        var cache = new Dictionary<int, bool>();
        var (quesR, sumR) = Scan(num.AsSpan(num.Length / 2));
        var (quesL, sumL) = Scan(num.AsSpan(0, num.Length / 2));
        return CanWin(isAlice: true, sumL - sumR, quesL - quesR);

        bool CanWin(bool isAlice, int balance, int remaining)
        {
            if (remaining == 0)
            {
                return isAlice && balance != 0
                   || !isAlice && balance == 0;
            }

            var key = remaining * 1_000_000 + balance;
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