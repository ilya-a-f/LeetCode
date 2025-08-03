public class MedianFinder
{
    MinHeap top = new();
    MaxHeap bot = new();
    
    public void AddNum(int num)
    {
        top.Enqueue(num);
        bot.Enqueue(top.PopMin());

        if (bot.Count > top.Count)
            top.Enqueue(bot.PopMax());
    }

    public double FindMedian()
    {
        if (top.Count > bot.Count)
            return top.Min;
        else
            return bot.Max / 2d + top.Min / 2d;        
    }
}

public class MinHeap : PriorityQueue<int, int>
{
    public int Min => Peek();
    public int PopMin() => Dequeue();
    public void Enqueue(int val) => Enqueue(val, val);
}

public class MaxHeap : PriorityQueue<int, int>
{
    public int Max => Peek();
    public int PopMax() => Dequeue();
    public void Enqueue(int val) => Enqueue(val, -val);
}