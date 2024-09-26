public class MyCalendar
{
    List<int> starts = new(), ends = new();

    public bool Book(int start, int end)
    {
        var index = Math.Abs(starts.BinarySearch(start) + 1);

        if (index > 0 && ends[index - 1] > start)
            return false;

        if (index < starts.Count && starts[index] < end)
            return false;

        starts.Insert(index, start);
        ends.Insert(index, end);
        return true;
    }
}