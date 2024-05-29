public class Solution
{
    public int MinimumSubarrayLength(int[] nums, int k)
    {
        var count = new int[sizeof(int) * 8];
        var counts = new int[nums.Length][];

        for (var i = 0; i < nums.Length; i++)
        {
            for (var j = 0; j < sizeof(int) * 8; j++)
                count[j] += (nums[i] >> j) & 1;
            
            counts[i] = count.ToArray();
        }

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
            Span<int> span = stackalloc int[sizeof(int) * 8];

            for (var i = 0; i < nums.Length; i++)
            {
                counts[i].CopyTo(span);

                if (i - length >= 0)
                    for (var j = 0; j < sizeof(int) * 8; j++)
                        span[j] -= counts[i - length][j];

                //Console.WriteLine(string.Join(", ", count));

                var or = 0;
                for (var j = 0; j < sizeof(int) * 8; j++)
                    if (span[j] > 0)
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