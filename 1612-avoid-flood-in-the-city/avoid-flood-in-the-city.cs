public class Solution
{
    public int[] AvoidFlood(int[] rains)
    {
        var result = new int[rains.Length];
        var dryDays = new List<int>();
        var fullLakes = new Dictionary<int, int>();

        for (var i = 0; i < rains.Length; i++)
        {
            switch (rains[i])
            {
                // dry day
                case 0:
                    result[i] = 1_000_000_000;
                    dryDays.Add(i);
                    break;

                // rainy day, lake is empty
                case var lake when lake > 0 && !fullLakes.ContainsKey(lake):
                    fullLakes[lake] = i;
                    result[i] = -1;
                    break;

                // rainy day, lake is full already
                case var lake when lake > 0 && fullLakes.ContainsKey(lake):
                    var fullDay = fullLakes[lake];
                    var index = ~dryDays.BinarySearch(fullDay);
                    if (index == dryDays.Count)
                        return [];

                    var dryDay = dryDays[index];
                    dryDays.RemoveAt(index);
                    result[dryDay] = lake;
                    fullLakes[lake] = i;
                    result[i] = -1;
                    break;
            }
        }

        return result;
    }
}