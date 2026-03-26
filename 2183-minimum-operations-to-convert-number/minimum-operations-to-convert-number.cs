public class Solution
{
    const int Low = 0;
    const int High = 1000;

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

            foreach (var num in nums)
            {
                if (TryOperation(x + num) ||
                    TryOperation(x - num) ||
                    TryOperation(x ^ num))
                    return operation + 1;
            }
        }

        return -1;

        bool TryOperation(int x)
        {
            if (x == goal)
                return true;

            if (Low <= x && x <= High && visited.Add(x))
                queue.Enqueue(x);

            return false;
        }
    }
}