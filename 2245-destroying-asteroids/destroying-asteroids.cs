public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long acc = mass;
        Array.Sort(asteroids);
        return asteroids.All(a => (acc += a) >= 2 * a);
    }
}