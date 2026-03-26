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

            foreach(var num in nums)
            {
                if (TryAndEnqueue(x + num) ||
                    TryAndEnqueue(x - num) ||
                    TryAndEnqueue(x ^ num))
                    return operation + 1;
            }
        }

        return -1;

        bool TryAndEnqueue(int x)
        {
            if (x == goal)
                return true;

            if (x < 0 || x > 1000)
                return false;

            if (visited.Add(x))
                queue.Enqueue(x);

            return false;
        }
    }
}