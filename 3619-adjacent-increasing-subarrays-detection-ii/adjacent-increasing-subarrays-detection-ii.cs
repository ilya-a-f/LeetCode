public class Solution
{
    public int MaxIncreasingSubarrays(IList<int> nums)
    {
        var k = 0;
        var len = 0;
        var prev = int.MinValue;
        var queue = new Queue<int>();

        foreach (var num in nums)
        {
            len = prev < num ? len + 1 : 1;
            prev = num;

            if (queue.Any())
            {
                if (queue.Peek() >= k + 1 && len >= k + 1)
                    k += 1;
                else
                    queue.Dequeue();
            }

            queue.Enqueue(len);
        }

        return k;
    }
}