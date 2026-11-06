public class UndergroundSystem
{
    Dictionary<int, (string, int)> activeTravels = [];
    Dictionary<(string, string), (int, int)> allTravels = [];

    public void CheckIn(int id, string stationName, int t)
    {
        activeTravels.Add(id, (stationName, t));        
    }

    public void CheckOut(int id, string stationName, int t)
    {
        activeTravels.Remove(id, out var start);
        var (startStation, startTime) = start;
        var key = (startStation, stationName);
        var (totalTime, totalCount) = allTravels.GetValueOrDefault(key);
        allTravels[key] = (totalTime + t - startTime, totalCount + 1);
    }

    public double GetAverageTime(string startStation, string endStation)
    {
        var key = (startStation, endStation);
        var (totalTime, totalCount) = allTravels[key];
        return 1d * totalTime / totalCount;        
    }
}