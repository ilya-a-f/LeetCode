public class Solution
{
    public IList<int> ToggleLightBulbs(IList<int> bulbs) =>
        bulbs.Aggregate(
            new HashSet<int>(),
            (set, b) =>
            {
                var _ = set.Add(b) || set.Remove(b);
                return set;
            },
            set => set.Order().ToList());

}