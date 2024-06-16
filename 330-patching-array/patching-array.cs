public class Solution
{
    public int MinPatches(int[] nums, int n)
    {
        var top = 0L;
        var result = 0;
        var queue = new Queue<int>(nums);

        while (top < n)
        {
            if (queue.TryPeek(out var peek) && peek <= top + 1)
            {
                top += queue.Dequeue();
            }
            else
            {
                top += top + 1;
                result += 1;
            }
        }

        return result;
    }
}