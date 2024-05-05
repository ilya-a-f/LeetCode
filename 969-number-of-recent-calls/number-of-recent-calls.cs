public class RecentCounter
{
    List<int> times = new();

    public RecentCounter() { }
    
    public int Ping(int t)
    {
        times.Add(t);
        var index = times.BinarySearch(t - 3_000);
        return index >= 0 ? times.Count - index : times.Count - ~index;
    }
}
