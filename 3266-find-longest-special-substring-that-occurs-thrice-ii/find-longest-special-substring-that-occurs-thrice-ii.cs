public class Solution
{
    public int MaximumLength(string s)
    {
        var left = 1;
        var right = s.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var res = CheckLength(mid);
            //Console.WriteLine($"mid={mid} res={res}");

            if (res)
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right == 0 ? -1 : right;

        bool CheckLength(int length)
        {
            Span<int> freq = stackalloc int['z' + 1];
            Span<int> special = stackalloc int['z' + 1];

            for (var i = 0; i < s.Length; i++)
            {
                freq[s[i]] += 1;

                if (i - length >= 0)
                    freq[s[i - length]] -= 1;

                if (freq[s[i]] == length)
                    special[s[i]] += 1;

                if (special[s[i]] >= 3)
                    return true;
            }

            return false;
        }
    }
}