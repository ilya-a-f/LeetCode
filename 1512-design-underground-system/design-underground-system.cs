using static System.Runtime.InteropServices.CollectionsMarshal;

record struct TravelCheckIn(string Station, int Time);
record struct TravelRoute(string Start, string End);
record struct TravelStats(int TotalTime, int Count);

public class UndergroundSystem
{
    Dictionary<int, TravelCheckIn> activeCheckIns = [];
    Dictionary<TravelRoute, TravelStats> routeStats = [];

    public void CheckIn(int id, string stationName, int time)
    {
        var checkIn = new TravelCheckIn(stationName, time);
        activeCheckIns.Add(id, checkIn);
    }

    public void CheckOut(int id, string stationName, int time)
    {
        activeCheckIns.Remove(id, out var checkIn);
        var route = new TravelRoute(checkIn.Station, stationName);
        ref var stats = ref GetValueRefOrAddDefault(routeStats, route, out _);
        stats.TotalTime += time - checkIn.Time;
        stats.Count += 1;
    }

    public double GetAverageTime(string startStation, string endStation)
    {
        var route = new TravelRoute(startStation, endStation);
        var (totalTime, count) = routeStats[route];
        return 1d * totalTime / count;
    }
}