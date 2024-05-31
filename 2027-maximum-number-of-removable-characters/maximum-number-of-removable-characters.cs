public class Solution
{
    public int MaximumRemovals(string s, string p, int[] removable)
    {
        var left = 0;
        var right = removable.Length;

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
            Span<bool> remove = stackalloc bool[s.Length];

            for (var i = 0; i < k; i++)
                remove[removable[i]] = true;

            for (int i = 0, j = 0; i < s.Length; i++)
            {
                if (remove[i])
                    continue;

                if (s[i] == p[j])
                    j += 1;

                if (j == p.Length)
                    return true;
            }

            return false;
        }
    }
}