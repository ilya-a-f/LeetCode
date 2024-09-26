public class MyCalendar
{
    List<int> starts = new();
    List<int> ends = new();
    
    public bool Book(int start, int end)
    {
        //Console.WriteLine("starts=" + string.Join(",", starts));
        //Console.WriteLine("ends=  " + string.Join(",", ends));

        //Console.WriteLine($"Book start={start}, end={end}");
        var index = Math.Abs(starts.BinarySearch(start) + 1);
        //Console.WriteLine("index="+index+ " element at index="+ends.ElementAtOrDefault(index));

        if (index > 0 && ends[index - 1] > start ||
            index < starts.Count && starts[index] < end)
        {
            //Console.WriteLine("=======FALSE");
            return false;
        }
        
        starts.Insert(index, start);
        ends.Insert(index, end);
        //Console.WriteLine("=========TRUE");
        return true;
        
    }
}