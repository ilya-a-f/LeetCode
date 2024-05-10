public class Solution
{
    public bool BuddyStrings(string s, string goal) =>
        s.Length == goal.Length && s.Zip(goal).Where(p => p.Item1 != p.Item2).ToList() switch
        {
            [] => s.GroupBy(c => c).Any(gr => gr.Count() > 1),
            [var a, var b] => (a.Item1, a.Item2) == (b.Item2, b.Item1),
            _ => false,
        };
}