public class Solution
{
    PriorityQueue<int, int> evn = new(Comparer<int>.Create((a, b) => a - b));
    PriorityQueue<int, int> odd = new(Comparer<int>.Create((a, b) => b - a));
    PriorityQueue<int, int> EvenOrOdd(int i) => ((i % 2 == 0) ? evn : odd);

    public int[] SortEvenOdd(int[] nums)
    {
        foreach (var i in Enumerable.Range(0, nums.Length))
            EvenOrOdd(i).Enqueue(nums[i], nums[i]);

        return Enumerable.Range(0, nums.Length)
            .Select(i => EvenOrOdd(i).Dequeue())
            .ToArray();
    }
}