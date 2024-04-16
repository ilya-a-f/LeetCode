public class Solution
{
    public int CountTriples(int n)
    {
        var set = Enumerable.Range(1, n).Select(i => i * i).ToHashSet();
        return set.Sum(a => set.Count(b => set.Contains(a + b)));
    }
}