public class Solution
{
    public int MinKBitFlips(int[] nums, int k)
    {
        var result = 0;
        var queue = new Queue<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (int.IsEvenInteger(nums[i] + queue.Count))
            {
                result += 1;
                queue.Enqueue(i + k - 1);
            }

            if (queue.TryPeek(out var peek) && peek == i)
                queue.Dequeue();
        }

        return queue.Any() ? -1 : result;
    }
}