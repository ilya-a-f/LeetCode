public class Solution
{
    public int FindRadius(int[] houses, int[] heaters)
    {
        Array.Sort(houses);
        Array.Sort(heaters);

        return houses.Max(house =>
        {
            var index = Array.BinarySearch(heaters, house);
            var heater = index >= 0 ? index : ~index;
            var left = GetRadius(house, heater - 1);
            var right = GetRadius(house, heater);
            return Math.Min(left, right);
        });

        int GetRadius(int house, int heater) => heater switch
        {
            _ when heater < 0 => int.MaxValue,
            _ when heater >= heaters.Length => int.MaxValue,
            _ => Math.Abs(heaters[heater] - house),
        };
    }
}