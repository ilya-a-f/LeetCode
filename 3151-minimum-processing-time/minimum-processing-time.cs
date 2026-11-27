public class Solution
{
    public int MinProcessingTime(IList<int> processorTime, IList<int> tasks)
    {
        var p = processorTime.OrderDescending().ToList();
        return tasks.Order().Chunk(4).Select((c, i) => c[^1] + p[i]).Max();
    }
}