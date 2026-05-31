public class Solution
{
    public bool AsteroidsDestroyed(int mass, int[] asteroids)
    {
        long total = mass;
        Array.Sort(asteroids);
        return asteroids.All(a =>
        {
            total += a;
            return (total - a) >= a;
        });
    }
}