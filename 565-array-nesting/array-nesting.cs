public class Solution
{
    public int ArrayNesting(int[] nums)
    {
        var result = 0;
        var length = 0;

        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];
            length += 1;

            if (nums[j] != nums[i])
            {
                (nums[j], nums[i]) = (nums[i], nums[j]);
            }
            else
            {
                i += 1;
                result = Math.Max(result, length);
                length = 0;
            }
        }

        return result;
    }
}