public class Solution
{
    public int MinStoneSum(int[] piles, int k)
    {
        var total = piles.Sum();
        var queue = new PriorityQueue<int, int>();
        queue.EnqueueRange(piles.Select(p => (p, -p)));

        while (k --> 0 && queue.TryPeek(out var pile, out _) && pile != 1)
        {
            total -= pile / 2;
            pile  -= pile / 2;
            queue.DequeueEnqueue(pile, -pile);
        }

        return total;
    }
}