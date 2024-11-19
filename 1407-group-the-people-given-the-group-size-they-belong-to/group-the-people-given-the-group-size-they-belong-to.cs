public class Solution
{
    public IList<IList<int>> GroupThePeople(int[] groupSizes)
    {
        var n = groupSizes.Length;
        var result = new List<IList<int>>();
        var groups = new Dictionary<int, IList<int>>();

        for (var i = 0; i < n; i++)
        {
            var groupSize = groupSizes[i];

            if (!groups.TryGetValue(groupSize, out var group))
                groups[groupSize] = group = [];
            
            group.Add(i);

            if (group.Count == groupSize)
            {
                groups.Remove(groupSize);
                result.Add(group);
            }
        }

        return result;
    }
}