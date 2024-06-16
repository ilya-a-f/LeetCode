public class Solution
{
    public int MinPatches(int[] nums, int n)
    {
        var result = 0;
        var canForm = 0L;
        var queue = new Queue<int>(nums);

        while (canForm < n)
        {
            var needNext = canForm + 1;

            if (queue.TryPeek(out var peek) && peek <= needNext)
            {
                canForm += queue.Dequeue();
            }
            else
            {
                canForm += needNext;
                result += 1;
            }
        }

        return result;
    }
}