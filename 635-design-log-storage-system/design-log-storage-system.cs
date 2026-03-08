public class LogSystem
{
    static readonly string Format = "yyyy:MM:dd:HH:mm:ss";
    static readonly string MinDate = DateTime.MinValue.ToString(Format);
    static readonly string MaxDate = DateTime.MaxValue.ToString(Format);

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
        var lower = (start[..i] + MinDate[i..], int.MinValue);
        var upper = (  end[..i] + MaxDate[i..], int.MaxValue);

        foreach (var log in logs.GetViewBetween(lower, upper))
            result.AddRange(log.Id);

        return result;
    }
}