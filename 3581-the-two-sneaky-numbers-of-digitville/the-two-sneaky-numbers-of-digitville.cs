public class Solution
{
    public int[] GetSneakyNumbers(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var pos = nums[i];

            if (nums[i] == nums[pos])
                i++;
            else
                (nums[i], nums[pos]) = (nums[pos], nums[i]);
        }

        return [nums[^2], nums[^1]];
    }
}