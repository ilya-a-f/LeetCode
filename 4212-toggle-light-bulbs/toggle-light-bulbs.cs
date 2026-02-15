public class Solution
{
    public IList<int> ToggleLightBulbs(IList<int> bulbs) => bulbs
        .GroupBy(bulb => bulb)
        .Where(gr => int.IsOddInteger(gr.Count()))
        .Select(gr => gr.Key)
        .Order()
        .ToList();
}