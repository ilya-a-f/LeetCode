public class Solution
{
    public bool AsteroidsDestroyed(long mass, int[] asteroids) =>
        asteroids.Order().All(a =>
        {
            var res = mass >= a;
            mass += a;
            return res;
        });
}