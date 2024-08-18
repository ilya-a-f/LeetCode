public class Solution
{
    List<int> factors = [2, 3, 5];
    
    public int NthUglyNumber(int n)
    {
        var queue = new PriorityQueue<long, long>();
        var seen = new HashSet<long>();
        queue.Enqueue(1, 1);
        var result = 0L;

        while (n > 0)
        {
            result = queue.Dequeue();
            if (seen.Add(result))
            {
                n--;

                foreach (var factor in factors)
                {
                    var next = factor * result;
                    queue.Enqueue(next, next);
                }
            }
        }

        return (int)result;
    }
}