public class Solution
{
    public int CountRatioSubarrays(int[] nums, int a, int b)
    {
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var (x, y) = (0, 0);

            for (var j = i; j < nums.Length; j++)
            {
                x += int.IsEvenInteger(nums[j]) ? 1 : 0;
                y += int.IsOddInteger (nums[j]) ? 1 : 0;

                if (x * b <= y * a)
                    result += 1;
            }
        }

        return result;
    }
}