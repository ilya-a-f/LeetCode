public class Solution
{
    public int MinStoneSum(int[] piles, int k)
    {
        var result = 0;
        var queue = new PriorityQueue<int, int>();
        foreach (var pile in piles)
        {
            result += pile;
            queue.Enqueue(pile, -pile);
        }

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