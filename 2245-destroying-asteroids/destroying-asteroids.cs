public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        var acc = 0L;
        return asteroids.Order().All(a => (acc += a) + mass >= 2 * a);
    }
}