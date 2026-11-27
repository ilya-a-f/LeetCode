using static System.Runtime.InteropServices.CollectionsMarshal;

public class HitCounter
{
    int totalHits = 0;
    Queue<int> queue = [];
    Dictionary<int, int> counter = [];

    public HitCounter() { }

    public void Hit(int timestamp)
    {
        ref var hits = ref GetValueRefOrAddDefault(
            counter, timestamp, out var exists);

        if (!exists)
            queue.Enqueue(timestamp);

        hits += 1;
        totalHits += 1;
        RemoveStaleHits(timestamp);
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