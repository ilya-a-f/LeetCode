public class Solution
{
    public int RemoveDuplicates(Span<int> nums)
    {
        var count = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            var num = nums[i];

            if (nums[..count] is [.., var x, var y] &&
                x == num && y == num)
                continue;
            
            nums[count++] = num;
        }

        return count;
    }
}