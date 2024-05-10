public class Solution
{
    public int[] KthSmallestPrimeFraction(int[] arr, int k)
    {
        var queue = new PriorityQueue<(int i, int j), double>();

        for (var i = 0; i < arr.Length - 1; i++)
        for (var j = i + 1; j < arr.Length; j++)
        {
            var element = (i, j);
            var priority = -1d * arr[i] / arr[j];
            queue.Enqueue(element, priority);

            if (queue.Count > k)
                queue.Dequeue();
        }

        var answer = queue.Peek();
        return [arr[answer.i], arr[answer.j]];
    }
}