using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaximumWidth(int[] planks)
    {
        var result = 0;
        var freq = new Dictionary<int, int>(planks.Length);

        foreach (var plank in planks)
        {
            ref var count = ref GetValueRefOrAddDefault(freq, plank, out _);
            result = Math.Max(result, count += 1);
        }

        var widths = new Dictionary<int, int>(freq);

        foreach (var (height1, count1) in freq)
        foreach (var (height2, count2) in freq)
        {
            if (height2 < height1)
                continue;

            var count = Math.Min(count1, count2);
            if (height1 == height2)
                count /= 2;

            var height = height1 + height2;
            ref var width = ref GetValueRefOrAddDefault(widths, height, out _);
            result = Math.Max(result, width += count);
        }

        return result;
    }
}