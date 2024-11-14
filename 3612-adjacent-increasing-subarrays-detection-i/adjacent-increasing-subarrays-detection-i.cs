public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        var len = 0;
        var prev = null as int?;
        var queue = new Queue<int>(k);

        foreach (var num in nums)
        {
            len = prev < num ? len + 1 : 1;
            queue.Enqueue(len);
            prev = num;

            if (queue.Count > k && queue.Dequeue() >= k && len >= k)
                return true;
        }

        return false;
    }
}