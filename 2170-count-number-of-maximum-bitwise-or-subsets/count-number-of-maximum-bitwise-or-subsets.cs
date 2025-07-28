public class Solution
{
    public int CountMaxOrSubsets(int[] nums)
    {
        var result = 0;
        var maximum = 0;

        foreach (var num in nums)
            maximum |= num;

        Search(index: 0, current: 0);
        return result;

        void Search(int index, int current)
        {
            if (index == nums.Length && current != maximum)
                return;

            if (current == maximum)
            {
                result += 1 << (nums.Length - index);
                return;
            }

            Search(index + 1, current | nums[index]);
            Search(index + 1, current);
        }
    }
}