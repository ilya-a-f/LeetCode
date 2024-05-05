public class RecentCounter
{
    SortedSet<int> times = new();

    public RecentCounter()
    {
    }
    
    public int Ping(int t)
    {
        times.Add(t);
        return times.GetViewBetween(t - 3000, t).Count;
    }
}
