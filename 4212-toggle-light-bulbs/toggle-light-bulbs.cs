public class Solution
{
    public IList<int> ToggleLightBulbs(IList<int> bulbs) => bulbs
        .CountBy(bulb => bulb)
        .Where(gr => int.IsOddInteger(gr.Value))
        .Select(gr => gr.Key)
        .Order()
        .ToList();
}