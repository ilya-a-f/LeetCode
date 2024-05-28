public class Solution
{
    public int EqualSubstring(string s, string t, int maxCost)
    {
        var sum = 0;
        var prefix = new int[s.Length];
        for (var i = 0; i < s.Length; i++)
            sum = prefix[i] = sum + Math.Abs(s[i] - t[i]);

        var left = 0;
        var right = s.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckLength(int length)
        {
            var cost = 0;

            for (var i = 0; i < s.Length; i++)
            {
                cost = prefix[i];
                if (i - length >= 0)
                    cost -= prefix[i - length];

                if (i >= length - 1 && cost <= maxCost)
                    return true;
            }

            return false;
        }
    }
}