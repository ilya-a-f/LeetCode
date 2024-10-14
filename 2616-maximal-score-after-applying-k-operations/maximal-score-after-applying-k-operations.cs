public class Solution
{
    public long MaxKelements(int[] nums, int k)
    {
        var score = 0L;
        var items = nums.Select(num => (num, -num));
        var queue = new PriorityQueue<int, int>(items);

        while (k --> 0)
        {
            var num = queue.Dequeue();
            if (num == 1)
                return score + k + 1;

            score += num;
            num = (num + 2) / 3;
            queue.Enqueue(num, -num);
        }

        return score;
    }
}