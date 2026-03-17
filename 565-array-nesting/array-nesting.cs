public class Solution
{
    public int ArrayNesting(int[] nums)
    {
        var result = 0;
        var length = 0;

        for (var i = 0; i < nums.Length;)
        {
            length += 1;
            var j = nums[i];

            if (nums[j] != nums[i])
            {
                (nums[j], nums[i]) = (nums[i], nums[j]);
            }
            else
            {
                result = Math.Max(result, length);
                length = 0;
                i += 1;
            }
        }

        return result;
    }
}