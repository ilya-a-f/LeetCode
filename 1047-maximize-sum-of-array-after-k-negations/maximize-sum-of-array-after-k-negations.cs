public class Solution
{
    public int LargestSumAfterKNegations(int[] nums, int k)
    {
        var items = nums.Select(num => (num, num));
        var queue = new PriorityQueue<int, int>(items);

        while (k-- > 0)
        {
            var num = queue.Dequeue();
            queue.Enqueue(-num, -num);
        }

        return queue.UnorderedItems.Sum(item => item.Element);
    }
}