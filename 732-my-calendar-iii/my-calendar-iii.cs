public class MyCalendarThree
{
    SortedDictionary<int, int> dict = new();
    
    public int Book(int start, int end)
    {
        dict[start] = dict.GetValueOrDefault(start) + 1;
        dict[end] = dict.GetValueOrDefault(end) - 1;

        var sum = 0;
        var max = 0;

        foreach (var (key, value) in dict)
            max = Math.Max(max, sum += value);

        return max;
    }
}

/**
 * Your MyCalendarThree object will be instantiated and called as such:
 * MyCalendarThree obj = new MyCalendarThree();
 * int param_1 = obj.Book(startTime,endTime);
 */