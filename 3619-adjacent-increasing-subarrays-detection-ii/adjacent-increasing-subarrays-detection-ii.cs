public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var k = 0;
        var len = 0;
        var prev = int.MinValue;
        var queue = new Queue<int>(nums.Count / 2);

        foreach (var num in nums)
        {
            len = prev < (prev = num) ? len + 1 : 1;

            if (queue.TryPeek(out var peek) && peek >= k + 1 && len >= k + 1)
                k += 1;
            else
                queue.TryDequeue(out _);

            queue.Enqueue(len);
        }

        return k;
    }
}