public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long total = 0;
        return asteroids.Order().All(a => (total += a) + mass >= 2 * a);
    }
}