public class Solution
{
    List<int> factors = [2, 3, 5];
    
    public int NthUglyNumber(int n)
    {
        var queue = new PriorityQueue<int, int>();
        var seen = new HashSet<int>();
        queue.Enqueue(1, 1);
        var result = 0;

        while (n > 0)
        {
            result = queue.Dequeue();
            if (seen.Add(result))
            {
                n--;

                foreach (var factor in factors)
                {
                    var next = 1L * factor * result;
                    if (next > result && next <= int.MaxValue)
                        queue.Enqueue((int)next, (int)next);
                }
            }
        }

        return result;
    }
}