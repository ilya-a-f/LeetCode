public class MedianFinder
{
    int totalCount;
    MinHeap top = new();
    MaxHeap bot = new();
    
    public void AddNum(int num)
    {
        totalCount += 1;
        top.Enqueue(num);
        var min = top.Dequeue();
        bot.Enqueue(min);

        if (bot.Count > totalCount / 2)
        {
            var max = bot.Dequeue();
            top.Enqueue(max);
        }
    }

    public double FindMedian()
    {
        if (int.IsOddInteger(totalCount))
            return top.Peek();
        else
            return bot.Peek() / 2d + top.Peek() / 2d;        
    }
}

public class MinHeap : PriorityQueue<int, int>
{
    public void Enqueue(int val) => Enqueue(val, val);
}

public class MaxHeap : PriorityQueue<int, int>
{
    public void Enqueue(int val) => Enqueue(val, -val);
    public int Max => Peek();
}