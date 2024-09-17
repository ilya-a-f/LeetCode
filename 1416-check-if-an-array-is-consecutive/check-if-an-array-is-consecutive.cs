public class Solution
{
    const int marked = 1 << 30;
    const int unmark = ~marked;

    public bool IsConsecutive(int[] nums)
    {
        var result = true;
        var min = nums.Min();

        foreach (var num in nums)
        {
            var idx = (num & unmark) - min;

            if (idx >= nums.Length || (nums[idx] & marked) > 0)
            {
                result = false;
                break;
            }

            nums[idx] |= marked;
        }


        foreach (ref var num in nums.AsSpan())
            num &= unmark;

        //Console.WriteLine(string.Join(",", nums));


        return result;
    }
}