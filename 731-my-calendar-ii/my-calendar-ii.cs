public class MyCalendarTwo
{
    SortedDictionary<int, int> dict = new();

    public bool Book(int start, int end)
    {
        dict[start] = dict.GetValueOrDefault(start) + 1;
        dict[end] = dict.GetValueOrDefault(end) - 1;

        var booking = 0;

        foreach (var val in dict.Values)
        {
            if ((booking += val) > 2)
            {
                dict[start] -= 1;
                dict[end] += 1;
                return false;
            }
        }
            
        return true;
    }
}
