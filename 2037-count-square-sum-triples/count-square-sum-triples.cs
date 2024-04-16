public class Solution
{
    public int CountTriples(int n)
    {
        var set = Enumerable.Range(1, n).Select(i => i * i).ToHashSet();
        return set.Sum(a2 => set.Count(b2 => set.Contains(a2 + b2)));
    }
}