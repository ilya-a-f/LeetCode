public class HitCounter
{
    Queue<int> queue = [];

    public HitCounter() { }

    public void Hit(int timestamp)
    {
        queue.Enqueue(timestamp);
        DequeueOldTimestamps(timestamp);
    }

    public int GetHits(int timestamp)
    {
        DequeueOldTimestamps(timestamp);
        return queue.Count;        
    }
    void DequeueOldTimestamps(int timestamp)
    {
        while (queue.TryPeek(out var peek) &&
            timestamp >= peek + 300)
            queue.Dequeue();
    }
}