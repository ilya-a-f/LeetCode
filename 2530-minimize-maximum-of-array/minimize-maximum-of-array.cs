public class Solution
{
    public int MinimizeArrayValue(int[] nums)
    {
        var left = nums.Min();
        var right = nums.Max();

        while (left <= right)
        {
            var mid = left + (right - left) / 2;

            if (CheckMax(mid))
                right = mid - 1;
            else
                left = mid + 1;
        }        

        return left;

        bool CheckMax(int max)
        {
            //Console.WriteLine($"Check max={max}");
            var overflow = 0L;

            for (var i = 1; i <= nums.Length; i++)
            {
                overflow = Math.Max(0, nums[^i] + overflow - max);
                //Console.WriteLine($"i={i} carry={carry}");
            }

            //Console.WriteLine($"res={carry > 0}");
            return overflow == 0;
        }
    }
}