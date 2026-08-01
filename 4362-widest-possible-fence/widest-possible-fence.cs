public class Solution
{
    public int MaximumWidth(int[] planks)
    {
        var dict = new Dictionary<int, int>();
        var result = new Dictionary<int, int>();

        foreach (var plank in planks)
        {
            dict[plank] = dict.GetValueOrDefault(plank) + 1;
            result[plank] = result.GetValueOrDefault(plank) + 1;
        }

        foreach (var (height1, count1) in dict)
        foreach (var (height2, count2) in dict)
        {
            if (height2 < height1)
                continue;

            var count = Math.Min(count1, count2);
            if (height1 == height2)
                count /= 2;

            var height = height1 + height2;
            result.TryAdd(height, 0);
            result[height] += count;
        }

        return result.Values.Max();
    }
}