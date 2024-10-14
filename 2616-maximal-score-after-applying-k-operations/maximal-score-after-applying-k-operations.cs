public class Solution
{
    public long MaxKelements(int[] nums, int k)
    {
        var score = 0L;
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(nums.Select(num => (num, -num)));

        while (k --> 0)
        {
            queue.TryPeek(out var num, out _);
            score += num;
            num = (num + 2) / 3;
            queue.DequeueEnqueue(num, -num);
        }

        return score;
    }
}