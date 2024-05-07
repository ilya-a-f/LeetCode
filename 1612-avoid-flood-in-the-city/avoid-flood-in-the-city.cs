public class Solution
{
    public int[] AvoidFlood(int[] rains)
    {
        var result = new int[rains.Length];
        var dryDays = new SortedSet<int?>();
        var fullLakes = new Dictionary<int, int>();
        Array.Fill(result, -1);

        for (var i = 0; i < rains.Length; i++)
        {
            switch (rains[i])
            {
                // rainy day, could not flood
                case var lake when lake > 0 && !fullLakes.ContainsKey(lake):
                    fullLakes[lake] = i;
                    break;

                // rainy day, could flood
                case var lake when lake > 0 && fullLakes.ContainsKey(lake):
                    var fullDay = fullLakes[lake];
                    var dryDay = dryDays.GetViewBetween(fullDay, i).Min;

                    if (dryDay is null)
                        return [];
                
                    result[dryDay.Value] = lake;
                    dryDays.Remove(dryDay);
                    fullLakes[lake] = i;
                    break;

                // dry day
                case var lake when lake == 0:
                    dryDays.Add(i);
                    result[i] = 1_000_000_000;
                    break;
            }
        }

        return result;
    }
}