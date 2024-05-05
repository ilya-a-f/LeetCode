public class RecentCounter
{
    static SortedSet<int> times = new();

    public RecentCounter()
    {
        times.Clear();        
    }
    
    public int Ping(int t)
    {
        times.Add(t);
        return times.GetViewBetween(t - 3000, t).Count;
    }
}
