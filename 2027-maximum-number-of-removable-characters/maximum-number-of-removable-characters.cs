public class Solution
{
    public int MaximumRemovals(string s, string p, int[] removable)
    {
        var left = 0;
        var right = removable.Length;
        var prefix = BuildPrefix();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckK(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return right;

        bool CheckK(int k)
        {
            for (int i = 0, j = 0; i < s.Length; i++)
                if (prefix[i] >= k && s[i] == p[j] && ++j == p.Length)
                    return true;

            return false;
        }

        int[] BuildPrefix()
        {
            var prefix = new int[s.Length];
            Array.Fill(prefix, removable.Length);

            for (var i = 0; i < removable.Length; i++)
                prefix[removable[i]] = i;

            return prefix;
        }
    }
}