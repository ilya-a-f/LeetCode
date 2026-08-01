using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaximumWidth(int[] planks)
    {
        var heights = new Dictionary<int, int>();
        var lengths = new Dictionary<int, int>();

        foreach (var plank in planks)
        {
            GetValueRefOrAddDefault(heights, plank, out _)++;
            GetValueRefOrAddDefault(lengths, plank, out _)++;
        }

        foreach (var (height1, count1) in heights)
        foreach (var (height2, count2) in heights)
        {
            if (height1 >= height2)
            {
                var count = Math.Min(count1, count2);
                if (height1 == height2)
                    count /= 2;

                var height = height1 + height2;
                lengths.TryAdd(height, 0);
                lengths[height] += count;
            }
        }

        return lengths.Values.Max();
    }
}