public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids, long acc = 0) =>
        asteroids.Order().All(a => (acc += a) + mass >= 2 * a);
}