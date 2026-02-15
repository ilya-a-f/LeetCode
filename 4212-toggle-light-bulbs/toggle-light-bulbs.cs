public class Solution
{
    public IList<int> ToggleLightBulbs(IList<int> bulbs)
    {
        var set = new HashSet<int>();

        foreach (var b in bulbs)
        {
            var _ = set.Add(b) || set.Remove(b);
        }

        return set.Order().ToList();
    }
}