public class Solution
{
    public IList<IList<int>> MinimumAbsDifference(int[] arr)
    {
        Array.Sort(arr);
        var min = arr.Skip(1).Zip(arr).Min(p => p.First - p.Second);

        return arr.Skip(1).Zip(arr)
            .Where(p => p.First - p.Second == min)
            .Select(p => new List<int>() { p.Second, p.First })
            .ToList<IList<int>>();
    }
}