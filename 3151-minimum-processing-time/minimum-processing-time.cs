public class Solution
{
    public int MinProcessingTime(IList<int> processorTime, IList<int> tasks)
    {
        var t = tasks.OrderDescending().ToList();
        return processorTime.Order().Select((p, i) => p + t[i * 4]).Max();
    }
}