public class Solution
{
    public int FindDuplicate(int[] nums)
    {
        var result = int.MinValue;

        foreach (var num in nums)
        {
            var i = Math.Abs(num) - 1;
            if (int.IsNegative(nums[i]))
            {
                result = Math.Abs(num);
                break;
            }
            else
            {
                nums[i] *= -1;
            }
        }

        //foreach (ref var num in nums.AsSpan())
            //num = Math.Abs(num);

        return result;

    }
}