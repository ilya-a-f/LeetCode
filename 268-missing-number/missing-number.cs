public class Solution
{
    public int MissingNumber(int[] nums)
    {
        if (!nums.Contains(0))
            return 0;

        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i] - 1;

            if (j >= 0 && nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i++;
        }

        for (var i = 1; i <= nums.Length; i++)
            if (nums[i - 1] != i)
                return i;
            
        return int.MinValue;
    }
}