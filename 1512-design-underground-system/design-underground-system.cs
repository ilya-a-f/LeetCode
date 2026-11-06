using static System.Runtime.InteropServices.CollectionsMarshal;

record struct TravelStart(string Station, int Time);
record struct TravelKey(string Start, string End);
record struct TravelVal(int TotalTime, int Count);

public class UndergroundSystem
{
    Dictionary<int, TravelStart> activeTravels = [];
    Dictionary<TravelKey, TravelVal> allTravels = [];

    public void CheckIn(int id, string stationName, int t)
    {
        var start = new TravelStart(stationName, t);
        activeTravels.Add(id, start);
    }

    public void CheckOut(int id, string stationName, int t)
    {
        activeTravels.Remove(id, out var start);
        var key = new TravelKey(start.Station, stationName);
        ref var total = ref GetValueRefOrAddDefault(allTravels, key, out _);
        total.TotalTime += t - start.Time;
        total.Count += 1;
    }

    public double GetAverageTime(string startStation, string endStation)
    {
        var key = new TravelKey(startStation, endStation);
        var (totalTime, totalCount) = allTravels[key];
        return 1d * totalTime / totalCount;
    }
}