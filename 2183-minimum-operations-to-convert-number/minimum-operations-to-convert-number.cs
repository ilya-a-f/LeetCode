public class Solution
{
    public int MinimumOperations(int[] nums, int start, int goal)
    {
        var visited = new HashSet<int>();
        var queue = new Queue<int>();
        queue.Enqueue(start);
        visited.Add(start);

        for (var operation = 0; queue.Count > 0; operation++)
        for (var count = queue.Count; count > 0; count--)
        {
            var x = queue.Dequeue();
            if (x == goal)
                return operation;

            if (x < 0 || x > 1000)
                continue;

            foreach(var num in nums)
            {
                if (visited.Add(x + num))
                    queue.Enqueue(x + num);

                if (visited.Add(x - num))
                    queue.Enqueue(x - num);

                if (visited.Add(x ^ num))
                    queue.Enqueue(x ^ num);
            }
        }

        return -1;
    }
}