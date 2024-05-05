public class RecentCounter
{
    LinkedList<int> times = new();

    public RecentCounter()
    {
    }
    
    public int Ping(int t)
    {
        times.AddLast(t);
        while (times.First.Value < t - 3000)
            times.RemoveFirst();
        return times.Count;
    }
}
