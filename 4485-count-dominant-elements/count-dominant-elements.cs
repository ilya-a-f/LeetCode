public class Solution
{
    public int CountDominantElements(int[] nums)
    {
        var result = 0;
        var n = nums.Length;

        for (var i = 0; i < n; i++)
        {
            var sum =
                (i - 1 >= 0 ? nums[i - 1] : 0) +
                (i + 1 <  n ? nums[i + 1] : 0);

            var count =
                (i - 1 >= 0 ? 1 : 0) +
                (i + 1 <  n ? 1 : 0);

            if (nums[i] * count >= sum)
                result += 1;
        }

        return result;
    }
}