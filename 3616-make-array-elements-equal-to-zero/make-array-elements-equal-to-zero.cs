public class Solution
{
    public int CountValidSelections(int[] nums)
    {
        var left = 0;
        var right = nums.Sum();
        var result = 0;

        foreach (var num in nums)
        {
            if (num == 0)
            {
                result += (left - right) switch
                {
                     0 => 2,
                    +1 => 1,
                    -1 => 1,
                     _ => 0,
                };
            }
            else
            {
                left += num;
                right -= num;
            }
        }

        return result;
    }
}