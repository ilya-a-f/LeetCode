public class Solution
{
    public int[] GetSneakyNumbers(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i];

            if (nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]); // swapping
            else
                i++;
        }

        return nums[^2..];
    }
}