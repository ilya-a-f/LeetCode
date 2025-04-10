public class Solution
{
    public int[] FindErrorNums(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i] - 1;

            if (nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i++;
        }

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] != i + 1)
                return [nums[i], i + 1];
        }

        throw new Exception("Invalid input");
    }
}