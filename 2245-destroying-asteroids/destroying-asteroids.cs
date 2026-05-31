public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long acc = mass;
        return asteroids.Order().All(a => (acc += a) >= 2 * a);
    }
}