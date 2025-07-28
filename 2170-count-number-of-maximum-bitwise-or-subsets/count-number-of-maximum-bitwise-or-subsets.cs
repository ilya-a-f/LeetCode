public class Solution
{
    public int CountMaxOrSubsets(int[] nums)
    {
        var maximum = 0;
        foreach (var num in nums)
            maximum |= num;

        var result = 0;
        Search(index: 0, current: 0);
        return result;

        void Search(int index, int current)
        {
            if (current == maximum)
            {
                result += 1 << (nums.Length - index);
            }
            else if (index != nums.Length)
            {
                Search(index + 1, current);
                Search(index + 1, current | nums[index]);
            }
        }
    }
}