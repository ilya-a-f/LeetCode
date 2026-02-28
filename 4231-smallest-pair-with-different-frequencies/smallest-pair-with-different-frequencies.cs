public class Solution
{
    public int[] MinDistinctFreqPair(int[] nums)
    {
        var i = 0;
        Array.Sort(nums);

        // find x
        var (x, fx) = (nums[0], 0);
        for (; i < nums.Length && nums[i] == x; i++)
            fx += 1;

        // find y
        while (i < nums.Length)
        {
            var (y, fy) = (nums[i], 0);
            for (; i < nums.Length && nums[i] == y; i++)
                fy += 1;

            if (fx != fy)
                return [x, y];
        }

        return [-1, -1];
    }
}