using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaximumWidth(int[] planks)
    {
        var freq = new Dictionary<int, int>();
        var widths = new Dictionary<int, int>();
        var result = 0;

        foreach (var plank in planks)
        {
            GetValueRefOrAddDefault(freq, plank, out _) += 1;
            var count = ++GetValueRefOrAddDefault(widths, plank, out _);
            result = Math.Max(result, count);
        }

        foreach (var (height1, count1) in freq)
        foreach (var (height2, count2) in freq)
        {
            if (height2 < height1)
                continue;

            var count = Math.Min(count1, count2);
            if (height1 == height2)
                count /= 2;

            var height = height1 + height2;
            widths.TryAdd(height, 0);
            widths[height] += count;
            result = Math.Max(result, widths[height]);
        }

        return result;
    }
}