public class Solution
{
    public int CountMaxOrSubsets(int[] nums)
    {
        var result = 0;
        var maximum = 0;

        foreach (var num in nums)
            maximum |= num;

        for (var i = 0; i < nums.Length; i++)
            Search(i, current: 0);

        return result;

        void Search(int index, int current)
        {
            if (index == nums.Length)
            {
                if (current == maximum)
                    result += 1;

                return;
            }

            current |= nums[index];

            for (var i = index; i < nums.Length; i++)
                Search(i + 1, current);
        }
    }
}