public class Solution
{
    public int RemoveDuplicates(Span<int> nums)
    {
        var count = 0;

        foreach (var num in nums)
        {
            if (nums[..count] is not [.., var x, var y] ||
                x != num || y != num)
                nums[count++] = num;
        }

        return count;
    }
}