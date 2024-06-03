public class Solution
{
    public int MaxConsecutiveAnswers(string answerKey, int k)
    {
        var left = 0;
        var right = answerKey.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckLength(int len)
        {
            var count = 0;

            for (var i = 0; i < answerKey.Length; i++)
            {
                if (answerKey[i] == 'T')
                    count += 1;

                if (i - len >= 0 && answerKey[i - len] == 'T')
                    count -= 1;

                if (i >= len - 1 && (count + k >= len || count <= k))
                    return true;
            }

            return false;
        }
    }
}