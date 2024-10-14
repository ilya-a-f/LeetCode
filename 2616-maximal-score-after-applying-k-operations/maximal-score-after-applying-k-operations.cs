public class Solution
{
    public long MaxKelements(int[] nums, int k)
    {
        var score = 0L;
        var items = nums.Select(num => (num, -num));
        var queue = new PriorityQueue<int, int>(items);

        while (queue.TryPeek(out var num, out _) && num != 1 && k > 0)
        {
            k -= 1;
            score += num;
            num = (num + 2) / 3;
            queue.DequeueEnqueue(num, -num);
        }

        return score + k;
    }
}