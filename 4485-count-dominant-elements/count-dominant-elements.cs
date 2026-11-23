public class Solution
{
    public int CountDominantElements(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            var (count, sum) = (0, 0);

            if (i - 1 >= 0)
            {
                count += 1;
                sum += nums[i - 1];
            }

            if (i + 1 < n)
            {
                count += 1;
                sum += nums[i + 1];
            }

            if (nums[i] * count >= sum)
                result += 1;
        }

        return result;
    }
}