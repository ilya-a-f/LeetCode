public class Solution
{
    public int[] BuildArray(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] <= 0)
                continue;

            var curr = i;
            var first = nums[i];

            for (var next = nums[i]; next != i; next = nums[curr])
            {
                nums[curr] = -nums[next];
                curr = next;
            }

            nums[curr] = -first;
        }

        for (var i = 0; i < nums.Length; i++)
            nums[i] = -nums[i];

        return nums;
    }
}