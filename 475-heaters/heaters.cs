public class Solution
{
    public int FindRadius(int[] houses, int[] heaters)
    {
        Array.Sort(houses);
        Array.Sort(heaters);

        return houses.Max(house =>
        {
            var i = FindNearestHeater(house, heaters);
            var left = GetRadius(house, heaters, i);
            var right = GetRadius(house, heaters, i - 1);
            return Math.Min(left, right);
        });
    }

    public int GetRadius(int house, int[] heaters, int i) => i switch
    {
        _ when i < 0 => int.MaxValue,
        _ when i >= heaters.Length => int.MaxValue,
        _ => Math.Abs(heaters[i] - house),
    };

    public int FindNearestHeater(int house, int[] heaters)
    {
        var left = 0;
        var right = heaters.Length;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            if (heaters[mid] >= house)
            {
                right = mid;
            }
            else
            {
                left = mid + 1;
            }
        }

        return left;
    }
}