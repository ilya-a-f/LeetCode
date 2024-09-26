public class MyCalendar
{
    List<int> starts = new(), ends = new();

    public bool Book(int start, int end)
    {
        var i = Math.Abs(starts.BinarySearch(start) + 1);

        if (i < starts.Count && starts[i] < end ||
            i > 0 && ends[i - 1] > start)
            return false;

        starts.Insert(i, start);
        ends.Insert(i, end);
        return true;
    }
}