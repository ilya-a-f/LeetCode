public class Solution
{
    public int MaximumWidth(int[] planks)
    {
        var counts = new Dictionary<int, int>(); // height -> count
        var widths = new Dictionary<int, int>(); // height -> width

        foreach (var plank in planks)
        {
            counts[plank] = counts.GetValueOrDefault(plank) + 1;
            widths[plank] = widths.GetValueOrDefault(plank) + 1;
        }

        foreach (var (height1, count1) in counts)
        foreach (var (height2, count2) in counts)
        {
            if (height1 >= height2)
            {
                var count = Math.Min(count1, count2);
                if (height1 == height2)
                    count /= 2;

                var height = height1 + height2;
                widths.TryAdd(height, 0);
                widths[height] += count;
            }
        }

        return widths.Values.Max();
    }
}