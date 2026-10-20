public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefixDec = new int[n + 1];
        var prefixMax = new int[n + 1];

        prefixDec[0] = 0;
        prefixMax[0] = int.MinValue;

        for (var i = 0; i < n; i++)
        {
            var prev = i != 0 ? nums[i - 1] : int.MinValue;

            prefixDec[i + 1] = prefixDec[i] + (nums[i] < prev ? 1 : 0);
            prefixMax[i + 1] = Math.Max(prefixMax[i], nums[i]);

            // var j = (i - 1 + span.Length) % span.Length;
            // if (span[i] < span[j])
            //     step += 1;

        }

        Console.WriteLine(string.Join(",", prefixDec));
        Console.WriteLine(string.Join(",", prefixMax));

        for (var len = 1; len <= nums.Length; len++)
        {
            if (n % len == 0 && CheckLen(len))
                result += len;
        }

        return result;

        bool CheckLen(int len)
        {
            for (var i = 0; i < n / len; i++)
            {
                var start = i * len;
                var end = (i + 1) * len;

                if (!CheckSpan(start, end))
                    return false;
            }

            return true;
        }

        bool CheckSpan(int start, int end)
        {
            var prev = nums[end - 1];
            var step = nums[start] < prev ? 1 : 0;
            step += prefixDec[end] - prefixDec[start];
            if (step > 1)
                return false;

            for (var i = start; i < end && step <= 1; i++)
            {
                if (nums[i] < prefixMax[start])
                    return false;
            }

            return true;
        }
    }
}