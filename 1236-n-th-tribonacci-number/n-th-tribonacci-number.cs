public class Solution
{
    public int Tribonacci(int n) => n switch
    {
        0 => 0,
        1 => 1,
        2 => 1,
        _ => Enumerable.Repeat(0, n - 2).Aggregate(
                seed: (x: 0, y: 1, z: 1),
                func: (a, i) => (a.y, a.z, a.x + a.y + a.z),
                resultSelector: a => a.z)
    };
}