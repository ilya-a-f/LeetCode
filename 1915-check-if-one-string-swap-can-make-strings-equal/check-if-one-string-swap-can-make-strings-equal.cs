public class Solution
{
    public bool AreAlmostEqual(string s1, string s2) =>
        s1.Zip(s2).Where(p => p.First != p.Second).ToList() switch
        {
            [] => true,
            [var a, var b] => (a.First, a.Second) == (b.Second, b.First),
            _ => false,
        };
}