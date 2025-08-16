public class Solution
{
    public int MinOperations(string initial, string target)
    {
        var left = 0;
        var right = Math.Min(initial.Length, target.Length);

        while (left <= right)
        {
            var mid = (left + right) / 2;

            if (CheckLength(mid))
                left = mid + 1;
            else
                right = mid - 1;
        }

        return initial.Length - right + target.Length - right;

        bool CheckLength(int len)
        {
            for (var i = 0; i <= initial.Length - len; i++)
            for (var j = 0; j <= target.Length - len; j++)
            {
                var span1 = initial.AsSpan(i, len);
                var span2 = target.AsSpan(j, len);
                if (span1.SequenceEqual(span2))
                    return true;
            }

            return false;
        }
    }
}