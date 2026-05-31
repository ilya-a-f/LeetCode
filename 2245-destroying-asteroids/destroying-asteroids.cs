public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long acc = mass;
        Array.Sort(asteroids);
        return Array.TrueForAll(asteroids, a => (acc += a) >= 2 * a);
    }
}