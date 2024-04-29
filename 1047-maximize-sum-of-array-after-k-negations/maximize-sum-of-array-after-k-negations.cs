public class Solution
{
    public int LargestSumAfterKNegations(int[] nums, int k)
    {
        var items = nums.Select(num => (num, num));
        var queue = new PriorityQueue<int, int>(items);
        var result = nums.Sum();

        while (k-- > 0)
        {
            var num = queue.Dequeue();
            queue.Enqueue(-num, -num);
            result -= num * 2;
        }

        return result;
    }
}