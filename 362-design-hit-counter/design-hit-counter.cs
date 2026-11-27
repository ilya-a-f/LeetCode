public class HitCounter
{
    int totalHits = 0;
    Queue<int> timestamps = [];
    Dictionary<int, int> counter = [];

    public HitCounter() { }

    public void Hit(int timestamp)
    {
        if (counter.TryAdd(timestamp, 1))
            timestamps.Enqueue(timestamp);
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
        while (timestamps.TryPeek(out var peek) &&
            peek <= timestamp - 300)
        {
            counter.Remove(peek, out var hits);
            timestamps.Dequeue();
            totalHits -= hits;
        }
    }
}