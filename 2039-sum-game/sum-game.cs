public class Solution
{
    public bool SumGame(string num)
    {
        var cache = new Dictionary<(int, int), bool>();
        var (quesR, sumR) = Scan(num.AsSpan(num.Length / 2));
        var (quesL, sumL) = Scan(num.AsSpan(0, num.Length / 2));
        var pairs = Math.Min(quesR, quesL);
        quesL -= pairs;
        quesR -= pairs;
        var isLeft = quesL > 0;
        return CanWin(true, sumL - sumR, quesL + quesR);

        bool CanWin(bool isAlice, int diff, int ques)
        {
            if (ques == 0)
                return isAlice && diff != 0 || !isAlice && diff == 0;

            var key = (diff, ques);
            if (cache.TryGetValue(key, out var result))
                return result;

            for (var i = 0; i <= 9; i++)
            {
                if (isLeft && !CanWin(!isAlice, diff + i, ques - 1))
                    return cache[key] = true;

                if (!isLeft && !CanWin(!isAlice, diff - i, ques - 1))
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