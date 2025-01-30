public class Solution
{
    public int[] GetSneakyNumbers(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];

            (nums[i], nums[j]) = (nums[j], nums[i]); // swap

            if (nums[i] == nums[j])
                i++;
        }

        return nums[^2..];
    }
}