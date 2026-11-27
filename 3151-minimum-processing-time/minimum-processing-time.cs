public class Solution
{
    public int MinProcessingTime(IList<int> processorTime, IList<int> tasks)
    {
        int[] t = [..tasks.OrderDescending().Where((_, i) => i % 4 == 0)];
        return processorTime.Order().Zip(t).Max(p => p.First + p.Second);
    }
}