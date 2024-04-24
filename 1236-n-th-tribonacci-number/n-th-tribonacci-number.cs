public class Solution
{
    public int Tribonacci(int n) =>
        Enumerable.Repeat(0, n).Aggregate(
            seed: (x: 1, y: 0, z: 0),
            func: (a, _) => (a.y, a.z, a.x + a.y + a.z),
            resultSelector: a => a.z);
}