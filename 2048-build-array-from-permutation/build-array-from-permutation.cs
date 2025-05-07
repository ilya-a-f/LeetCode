public class Solution
{
    public int[] BuildArray(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (IsMarked(nums[i]))
                continue;

            var j = i;
            var first = nums[i];
            var next = nums[i];

            while (nums[j] != i)
            {
                next = nums[j];
                nums[j] = Mark(nums[next]);
                j = next;
            }

            nums[j] = Mark(first);
        }

        for (var i = 0; i < nums.Length; i++)
            nums[i] = Unmark(nums[i]);

        return nums;

        int Mark(int num) => num ^= int.MinValue;
        int Unmark(int num) => num ^= int.MinValue;
        bool IsMarked(int num) => (num & int.MinValue) != 0;
    }
}