public class Solution
{
    public int FindRadius(int[] houses, int[] heaters)
    {
        Array.Sort(heaters);

        return houses.Max(house =>
        {
            var i = FindNearestHeater(house, heaters);
            var left = GetRadius(house, heaters, i);
            var right = GetRadius(house, heaters, i - 1);
            return Math.Min(left, right);
        });
    }

    public int GetRadius(int house, int[] heaters, int i)
    {
        return i switch
        {
            _ when i < 0 => int.MaxValue,
            _ when i >= heaters.Length => int.MaxValue,
            _ => Math.Abs(heaters[i] - house),
        };
    }

    public int FindNearestHeater(int house, int[] heaters)
    {
        var l = 0;
        var r = heaters.Length;

        while (l < r)
        {
            var m = l + (r - l) / 2;

            if (heaters[m] >= house)
            {
                r = m;
            }
            else
            {
                l = m + 1;
            }
        }

        return l;
    }
}