public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefix = new int[n + 1];

        for (var len = 1; len <= nums.Length; len++)
        {
            if (n % len == 0 && CheckLen(len))
                result += len;
        }

        return result;

        bool CheckLen(int len)
        {
            var max = int.MinValue;

            for (var i = 0; i < n / len; i++)
            {
                var start = i * len;
                var end = (i + 1) * len;
                var span = nums.AsSpan(start..end);

                if (!CheckSpan(span, ref max))
                    return false;
            }

            return true;
        }

        bool CheckSpan(Span<int> span, ref int prevMax)
        {
            var step = 0;
            var currMax = int.MinValue;

            for (var i = 0; i < span.Length && step <= 1; i++)
            {
                if (span[i] < prevMax)
                    return false;
                
                var j = (i - 1 + span.Length) % span.Length;

                if (span[i] < span[j])
                    step += 1;

                currMax = Math.Max(currMax, span[i]);
            }

            prevMax = currMax;
            return step <= 1;
        }
    }
}