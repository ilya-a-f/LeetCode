public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long total = 0;
        Array.Sort(asteroids);
        return asteroids.All(a => (total += a) + mass >= 2 * a);
    }
}