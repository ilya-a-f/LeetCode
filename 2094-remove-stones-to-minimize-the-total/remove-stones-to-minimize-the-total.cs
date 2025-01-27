public class Solution
{
    public int MinStoneSum(int[] piles, int k)
    {
        var queue = new PriorityQueue<int, int>();
        var items = piles.Select(p => (p, -p));
        queue.EnqueueRange(items);

        while (k --> 0 && queue.TryPeek(out var pile, out _) && pile != 1)
        {
            pile = (pile + 1) / 2;
            queue.DequeueEnqueue(pile, -pile);
        }

        return queue.UnorderedItems.Sum(item => item.Element);
    }
}