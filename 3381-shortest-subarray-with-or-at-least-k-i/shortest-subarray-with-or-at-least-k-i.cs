public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var left = 1;
        var right = nums.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            if (CheckLength(mid))
                right = mid;
            else
                left = mid + 1;
        }

        return CheckLength(left) ? left : -1;

        bool CheckLength(int len)
        {
            //Console.WriteLine($"CheckLenght={len}");
            var result = false;
            for (var i = 0; i <= nums.Length - len; i++)
            {
                //Console.WriteLine($"Start i={i} len={len}");
                var or = 0;

                for (var j = i; j < i + len; j++)
                    or |= nums[j];

                if (or >= k)
                    result |= true;

                //Console.WriteLine($"End i={i} result={result}");
            }

            //Console.WriteLine($"Check {len} = {result}");
            return result;
        }
    }
}