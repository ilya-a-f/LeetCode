using static System.Runtime.InteropServices.CollectionsMarshal;

record struct TravelStart(string Station, int Time);
record struct TravelRoute(string Start, string End);
record struct TravelStats(int TotalTime, int Count);

public class UndergroundSystem
{
    Dictionary<int, TravelStart> activeTravels = [];
    Dictionary<TravelRoute, TravelStats> allTravels = [];

    public void CheckIn(int id, string stationName, int t)
    {
        var start = new TravelStart(stationName, t);
        activeTravels.Add(id, start);
    }

    public void CheckOut(int id, string stationName, int t)
    {
        activeTravels.Remove(id, out var start);
        var route = new TravelRoute(start.Station, stationName);
        ref var stats = ref GetValueRefOrAddDefault(allTravels, route, out _);
        stats.TotalTime += t - start.Time;
        stats.Count += 1;
    }

    public double GetAverageTime(string startStation, string endStation)
    {
        var route = new TravelRoute(startStation, endStation);
        var (totalTime, count) = allTravels[route];
        return 1d * totalTime / count;
    }
}