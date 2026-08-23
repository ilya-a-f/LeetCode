public class Solution
{
    public bool SumGame(string num)
    {
        var (quesR, sumR) = Scan(num.AsSpan(num.Length / 2));
        var (quesL, sumL) = Scan(num.AsSpan(0, num.Length / 2));

        var sign = quesL > quesR ? +1 : -1;
        var cache = new Dictionary<(int, int), bool>();
        var aliceIsLast = int.IsEvenInteger(quesL - quesR);
        return CanWin(sumL - sumR, Math.Abs(quesL - quesR));

        bool CanWin(int diff, int remaining)
        {
            if (remaining == 0)
                return aliceIsLast && diff != 0;

            var key = (diff, remaining);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i <= 9; i++)
            {
                if (!CanWin(diff + sign * i, remaining - 1))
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