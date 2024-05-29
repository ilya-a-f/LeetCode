public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var left = 1;
        var right = nums.Length;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckLength(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }

        return left > nums.Length ? -1 : left;

        bool CheckLength(int length)
        {
            //Console.WriteLine("Checking length " + length);
            Span<int> count = stackalloc int[sizeof(int) * 8];

            for (var i = 0; i < nums.Length; i++)
            {
                //Console.WriteLine($"i={i} num={nums[i]}");

                for (var j = 0; j < sizeof(int) * 8; j++)
                    count[j] += (nums[i] >> j) & 1;

                if (i - length >= 0)
                    for (var j = 0; j < sizeof(int) * 8; j++)
                        count[j] -= (nums[i - length] >> j) & 1;

                //Console.WriteLine(string.Join(", ", count));

                var or = 0;
                for (var j = 0; j < sizeof(int) * 8; j++)
                    if (count[j] > 0)
                        or += 1 << j;

                //Console.WriteLine($"or={or}");
                if (or >= k)
                {
                    //Console.WriteLine("Result - true");

                    return true;
                }
            }

            //Console.WriteLine("Result - false");
            return false;
        }
    }
}