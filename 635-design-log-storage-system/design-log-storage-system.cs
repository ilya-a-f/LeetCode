public class LogSystem
{
    static readonly string Min = "0000:00:00:00:00:00";
    static readonly string Max = "9999:99:99:99:99:99";

    SortedSet<(string Timestamp, int Id)> logs = new();

    public void Put(int id, string timestamp)
    {
        logs.Add((timestamp, id));
    }

    public IList<int> Retrieve(string start, string end, string granularity)
    {
        var i = granularity switch
        {
            "Year"   =>  4,
            "Month"  =>  7,
            "Day"    => 10,
            "Hour"   => 13,
            "Minute" => 16,
            "Second" => 19,
                   _ =>  0,
        };

        var result = new List<int>();
        var lower = (start[..i] + Min[i..], int.MinValue);
        var upper = (  end[..i] + Max[i..], int.MaxValue);

        foreach (var log in logs.GetViewBetween(lower, upper))
            result.Add(log.Id);

        return result;
    }
}