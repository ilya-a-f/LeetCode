public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long total = 0;
        return asteroids.Order().All(a => 2 * a <= (total += a) + mass);
    }
}