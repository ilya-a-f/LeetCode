public class HitCounter
{
    Queue<int> queue = [];

    public HitCounter() { }

    public void Hit(int timestamp)
    {
        queue.Enqueue(timestamp);
        RemoveStale(timestamp);
    }

    public int GetHits(int timestamp)
    {
        RemoveStale(timestamp);
        return queue.Count;
    }

    private void RemoveStale(int timestamp)
    {
        while (queue.TryPeek(out var peek) &&
            timestamp - peek >= 300)
            queue.Dequeue();
    }
}