using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaximumWidth(int[] planks)
    {
        var freq = new Dictionary<int, int>();
        var width = new Dictionary<int, int>();

        foreach (var plank in planks)
        {
            GetValueRefOrAddDefault(freq, plank, out _) += 1;
            GetValueRefOrAddDefault(width, plank, out _) += 1;
        }

        foreach (var (height1, count1) in freq)
        foreach (var (height2, count2) in freq)
        {
            if (height2 < height1)
                continue;

            var height = height1 + height2;
            var count = Math.Min(count1, count2);

            if (height1 == height2)
                count /= 2;

            width.TryAdd(height, 0);
            width[height] += count;
        }

        return width.Values.Max();
    }
}