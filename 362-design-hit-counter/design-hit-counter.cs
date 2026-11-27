public class HitCounter
{
    int totalHits = 0;
    Queue<int> queue = [];
    Dictionary<int, int> counter = [];

    public HitCounter() { }

    public void Hit(int timestamp)
    {
        if (counter.TryAdd(timestamp, 1))
            queue.Enqueue(timestamp);
        else
            counter[timestamp] += 1;

        RemoveStaleHits(timestamp);
        totalHits += 1;
    }

    public int GetHits(int timestamp)
    {
        RemoveStaleHits(timestamp);
        return totalHits;
    }

    private void RemoveStaleHits(int timestamp)
    {
        while (queue.TryPeek(out var peek) &&
            peek <= timestamp - 300)
        {
            counter.Remove(peek, out var hits);
            totalHits -= hits;
            queue.Dequeue();
        }
    }
}