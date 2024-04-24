public class Solution
{
    public int Tribonacci(int n) => n == 0 ? 0 :
        Enumerable.Repeat(0, n - 1).Aggregate(
            seed: (x: 0, y: 0, z: 1),
            func: (a, i) => (a.y, a.z, a.x + a.y + a.z),
            resultSelector: a => a.z);
}