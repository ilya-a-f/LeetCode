public class Solution
{
    public int FindRadius(int[] houses, int[] heaters)
    {
        Array.Sort(heaters);

        var maxRadius = int.MinValue;

        foreach (var house in houses)
        {
            var (left, right) = FindNearestHeaters(heaters, house);
            Console.WriteLine($"h={house} l={left} r={right}");
            var radius = Math.Min(Math.Abs(right - house), Math.Abs(house - left));
            maxRadius = Math.Max(radius, maxRadius);
        }

        return maxRadius;
    }

    public (int left, int right) FindNearestHeaters(int[] heaters, int house)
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

        var left = l - 1 >= 0 ? heaters[l - 1] : int.MinValue;
        var right = l < heaters.Length ? heaters[l] : int.MaxValue;

        return (left, right);
    }
}