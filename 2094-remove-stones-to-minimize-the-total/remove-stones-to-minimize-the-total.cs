public class Solution
{
    public int MinStoneSum(int[] piles, int k)
    {
        var result = piles.Sum();
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(piles.Select(p => (p, -p)));

        while (k --> 0 && queue.TryPeek(out var pile, out _) && pile != 1)
        {
            var remove = pile / 2;
            result -= remove;
            pile -= remove;
            queue.DequeueEnqueue(pile, -pile);
        }

        return result;
    }
}