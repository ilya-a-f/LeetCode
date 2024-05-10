public class Solution
{
    public int[] KthSmallestPrimeFraction(int[] arr, int k)
    {
        var list = new List<(double f, int a, int b)>();
        var queue = new PriorityQueue<(int a, int b), double>();

        for (var i = 0; i < arr.Length - 1; i++)
        for (var j = i + 1; j < arr.Length; j++)
        {
            var element = (arr[i], arr[j]);
            var priority = 1d * arr[i] / arr[j];
            queue.Enqueue(element, -priority);
            if (queue.Count > k)
                queue.Dequeue();
        }

        var (a, b) = queue.Peek();
        return [a, b];
    }
}