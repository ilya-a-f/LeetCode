public class Solution
{
    public bool AreAlmostEqual(string s1, string s2) =>
        s1.Zip(s2).Where(p => p.Item1 != p.Item2).Take(3).ToList() switch
        {
            [] => true,
            [_] or [_, _, _] => false,
            [var a, var b] => (a.Item1, a.Item2) == (b.Item2, b.Item1),
        };
}