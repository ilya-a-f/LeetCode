public class MyCalendarTwo
{
    SortedDictionary<int, int> dict = new();
    
    public bool Book(int start, int end)
    {
        dict[start] = dict.GetValueOrDefault(start) + 1;
        dict[end] = dict.GetValueOrDefault(end) - 1;

        var sum = 0;

        foreach (var (key, value) in dict)
        {
            if ((sum += value) >= 3)
            {
                dict[start] -= 1;
                dict[end] += 1;
                return false;
            }
        }

        return true;
    }
}

/**
 * Your MyCalendarTwo object will be instantiated and called as such:
 * MyCalendarTwo obj = new MyCalendarTwo();
 * bool param_1 = obj.Book(start,end);
 */