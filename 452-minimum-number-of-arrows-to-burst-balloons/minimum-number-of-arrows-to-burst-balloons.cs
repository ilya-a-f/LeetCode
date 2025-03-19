public class Solution
{
    public int FindMinArrowShots(int[][] points)
    {
        var dict = points.GroupBy(p => p[0]).ToDictionary(gr => gr.Key);
        var set = new SortedSet<int>(points.Select(p => p[0]));
        var ends = new SortedList<int, int>();

        foreach (var point in points)
        {
            var end = point[1];
            ends.TryAdd(end, 0);
            ends[end] += 1;
        }

        var result = 0;

        for (var i = 0; i < ends.Count; i++)
        {
            var x = ends.GetKeyAtIndex(i);
            if (ends[x] == 0)
                continue;
            
            result += 1;
            
            while (set.Count > 0 && set.Min <= x)
            {
                var min = set.Min;
                set.Remove(min);

                foreach (var point in dict[min])
                    ends[point[1]] -= 1;
            }            
        }

        return result;
    }
}