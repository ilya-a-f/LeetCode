public class Solution
{
    public int MinimumIndex(IList<int> nums)
    {
        var (dominant, count) = FindDominant(nums);
        var (leftCount, leftLen) = (0, 0);
        var (rightCount, rightLen) = (count, nums.Count);

        for (var index = 0; index < nums.Count; index++)
        {
            leftLen += 1;
            rightLen -= 1;
            leftCount += nums[index] == dominant ? 1 : 0;
            rightCount -= nums[index] == dominant ? 1 : 0;

            if (leftCount > leftLen / 2 &&
                rightCount > rightLen / 2)
                return index;
        }

        return -1;
    }

    public (int dominant, int total) FindDominant(IList<int> nums)
    {
        var major = 0;
        var count = 0;
        var total = 0;

        foreach (var num in nums)
        {
            major = count == 0 ? num : major;
            count += major == num ? +1 : -1;
        }

        foreach (var num in nums)
        {
            total += num == major ? 1 : 0;
        }

        return (major, total);
    }
}