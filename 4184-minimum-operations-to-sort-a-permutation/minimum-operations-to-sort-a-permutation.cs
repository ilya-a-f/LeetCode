public class Solution
{
    public int MinOperations(int[] nums)
    {
        var n = nums.Length;

        if (n == 1)
            return 0;

        var dec = CountDec(nums);

        if (dec == 1)
        {
            var index = nums.IndexOf(0);
            return Math.Min(index, n - index + 2);
        }

        if (dec == n - 1)
        {
            Array.Reverse(nums);
            var index = nums.IndexOf(0);
            return Math.Min(index + 1, n - index + 1);
        }

        return -1;

        int CountDec(int[] nums)
        {
            var count = 0;
            var prev = nums[^1];

            foreach (var curr in nums)
            {
                count += curr < prev ? 1 : 0;
                prev = curr;
            }

            return count;
        }
    }
}