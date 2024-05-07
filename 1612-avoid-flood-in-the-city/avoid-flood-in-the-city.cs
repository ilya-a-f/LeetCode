public class Solution
{
    public int[] AvoidFlood(int[] rains)
    {
        var result = new int[rains.Length];
        var dryDays = new SortedSet<int?>();
        var fullLakes = new Dictionary<int, int>();

        for (var i = 0; i < rains.Length; i++)
        {
            switch (rains[i])
            {
                // dry day
                case 0:
                    dryDays.Add(i);
                    result[i] = 1_000_000_000;
                    break;

                // rainy day, lake is empty
                case var lake when lake > 0 && !fullLakes.ContainsKey(lake):
                    fullLakes[lake] = i;
                    result[i] = -1;
                    break;

                // rainy day, lake is full
                case var lake when lake > 0 && fullLakes.ContainsKey(lake):
                    var fullDay = fullLakes[lake];
                    var dryDay = dryDays.GetViewBetween(fullDay, i).Min;
                    if (dryDay is null)
                        return [];

                    dryDays.Remove(dryDay);
                    result[dryDay.Value] = lake;
                    fullLakes[lake] = i;
                    result[i] = -1;
                    break;
            }
        }

        return result;
    }
}