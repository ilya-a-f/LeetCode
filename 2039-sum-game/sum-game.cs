public class Solution
{
    public bool SumGame(string num)
    {
        var (quesL, sumL) = Scan(num.AsSpan(0, num.Length / 2));
        var (quesR, sumR) = Scan(num.AsSpan(num.Length / 2));
        var aliceIsLast = int.IsEvenInteger(quesL - quesR);
        var cache = new Dictionary<(int, int), bool>();
        var sign = quesL > quesR ? +1 : -1;
        var diff = Math.Abs(quesL - quesR);
        return CanWin(sumL - sumR, diff);

        bool CanWin(int balance, int remaining)
        {
            if (remaining == 0)
                return aliceIsLast && balance != 0 ||
                    !aliceIsLast && balance == 0;

            var key = (balance, remaining);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i <= 9; i++)
            {
                if (!CanWin(balance + sign * i, remaining - 1))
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