public class Solution
{
    public int SortableIntegers(int[] nums)
    {
        var result = 0;
        var n = nums.Length;
        var prefixDec = new int[n + 1];
        var prefixMax = new int[n + 1];
        var prefixMin = new int[n + 1];

        prefixDec[0] = 0;
        prefixMax[0] = int.MinValue;
        prefixMin[^1] = int.MaxValue;

        for (var i = 0; i < n; i++)
        {

            var prev = i != 0 ? nums[i - 1] : 0;
            var j = n - i - 1;

            prefixDec[i + 1] = prefixDec[i] + (nums[i] < prev ? 1 : 0);
            prefixMax[i + 1] = Math.Max(prefixMax[i], nums[i]);
            prefixMin[j] = Math.Min(prefixMin[j + 1], nums[j]);



            // var j = (i - 1 + span.Length) % span.Length;
            // if (span[i] < span[j])
            //     step += 1;

        }

        Console.WriteLine(string.Join(",", prefixDec));
        Console.WriteLine(string.Join(",", prefixMax));
        Console.WriteLine(string.Join(",", prefixMin));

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
            
            if (prefixMin[start] < prefixMax[start])
                return false;

            // for (var i = start; i < end && step <= 1; i++)
            // {
            //     if (nums[i] < prefixMax[start])
            //         return false;
            // }

            return true;
        }
    }
}