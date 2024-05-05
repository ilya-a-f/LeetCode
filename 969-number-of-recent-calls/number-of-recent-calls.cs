public class RecentCounter
{
    LinkedList<int> list = new();

    public RecentCounter() { }
    
    public int Ping(int t)
    {
        list.AddLast(t);

        while (list.First?.Value < t - 3_000)
            list.RemoveFirst();

        return list.Count;
    }
}