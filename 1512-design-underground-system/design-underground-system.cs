using static System.Runtime.InteropServices.CollectionsMarshal;

record struct CheckIn(string Station, int Time);
record struct Route(string Start, string End);
record struct Stats(int TotalTime, int Count);

public class UndergroundSystem
{
    Dictionary<int, CheckIn> activeCheckIns = [];
    Dictionary<Route, Stats> routeStats = [];

    public void CheckIn(int id, string stationName, int inTime)
    {
        activeCheckIns.Add(id, new CheckIn(stationName, inTime));
    }

    public void CheckOut(int id, string stationName, int outTime)
    {
        activeCheckIns.Remove(id, out var checkIn);
        var route = new Route(checkIn.Station, stationName);
        ref var stats = ref GetValueRefOrAddDefault(routeStats, route, out _);
        stats.TotalTime += outTime - checkIn.Time;
        stats.Count += 1;
    }

    public double GetAverageTime(string startStation, string endStation)
    {
        var route = new Route(startStation, endStation);
        var (totalTime, count) = routeStats[route];
        return 1d * totalTime / count;
    }
}