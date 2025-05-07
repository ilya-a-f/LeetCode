public class Solution
{
    public int[] BuildArray(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] <= 0)
                continue;

            var j = i;
            var first = nums[i];

            while (nums[j] != i)
            {
                var next = nums[j];
                nums[j] = -nums[next];
                j = next;
            }

            nums[j] = -first;
        }

        for (var i = 0; i < nums.Length; i++)
            nums[i] = -nums[i];

        return nums;
    }
}