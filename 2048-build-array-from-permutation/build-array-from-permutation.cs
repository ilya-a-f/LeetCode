public class Solution
{
    public int[] BuildArray(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
        {
            if (IsMarked(nums[i]))
                continue;

            var curr = i;
            var first = nums[i];

            while (nums[curr] != i)
            {
                var next = nums[curr];
                nums[curr] = Mark(nums[next]);
                curr = next;
            }

            nums[curr] = Mark(first);
        }

        for (var i = 0; i < nums.Length; i++)
        {
            nums[i] = Unmark(nums[i]);
        }

        return nums;
    }

    bool IsMarked(int num) => (num & int.MinValue) != 0;

    int Unmark(int num) => num &= ~int.MinValue;

    int Mark(int num) => num |= int.MinValue;
}