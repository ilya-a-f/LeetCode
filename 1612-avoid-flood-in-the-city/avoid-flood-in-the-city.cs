public class Solution
{
    public int[] AvoidFlood(int[] rains)
    {
        var result = new int[rains.Length];
        var dryDays = new SortedSet<int?>();
        var fullLakes = new Dictionary<int, int>();

        for (var i = 0; i < rains.Length; i++)
        {
            var lake = rains[i];

            // rainy day
            if (lake > 0)
            {
                result[i] = -1;

                if (fullLakes.TryAdd(lake, i))
                    continue;

                var fullDay = fullLakes[lake];
                var dryDay = dryDays.GetViewBetween(fullDay, i).Min;
                if (dryDay is null)
                    return [];
                
                result[dryDay.Value] = lake;
                dryDays.Remove(dryDay);
                fullLakes[lake] = i;
            }

            // dry day
            if (lake == 0)
            {
                result[i] = 1;
                dryDays.Add(i);
            }
        }

        return result;
    }
}