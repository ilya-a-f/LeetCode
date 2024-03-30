public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var i = 0;
        var stack = new Stack<int>();

        while (i < asteroids.Length)
        {
            if (!stack.TryPeek(out var peek) || peek < 0 || asteroids[i] > 0)
            {
                // no collision
                stack.Push(asteroids[i]);
                i += 1;
            }
            else // collision
            {
                if (peek <= -asteroids[i])
                {
                    stack.Pop();
                }
            
                if (peek >= -asteroids[i])
                {
                    i += 1;
                }
            }
        }

        return stack.Reverse().ToArray();
    }
}