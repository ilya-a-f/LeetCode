public class Solution
{
    public int LastStoneWeight(int[] stones)
    {
        var items = stones.Select(stone => (stone, -stone));
        var queue = new PriorityQueue<int, int>(items);

        while (queue.Count >= 2)
        {
            var y = queue.Dequeue();
            var x = queue.Dequeue();

            if (x != y)
                queue.Enqueue(y - x, x - y);
        }   

        queue.TryDequeue(out var result, out _);
        return result;
    }
}