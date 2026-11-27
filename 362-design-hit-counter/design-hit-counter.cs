public class HitCounter
{
    int totalHits = 0;
    const int WindowSize = 300;
    Queue<int> timestamps = new();
    Dictionary<int, int> counter = new();

    public HitCounter() { }

    public void Hit(int timestamp)
    {
        if (counter.TryAdd(timestamp, 0))
            timestamps.Enqueue(timestamp);

        RemoveStaleHits(timestamp);
        counter[timestamp] += 1;
        totalHits += 1;
    }

    public int GetHits(int timestamp)
    {
        RemoveStaleHits(timestamp);
        return totalHits;
    }

    private void RemoveStaleHits(int timestamp)
    {
        while (timestamps.TryPeek(out var peek)
            && timestamp - peek >= WindowSize)
        {
            counter.Remove(peek, out var hits);
            timestamps.Dequeue();
            totalHits -= hits;
        }
    }
}