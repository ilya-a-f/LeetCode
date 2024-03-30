public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var i = 0;
        var stack = new Stack<int>();

        while (i < asteroids.Length)
        {
            var peek = stack.DefaultIfEmpty(int.MinValue).First();
            if (stack.Count == 0 || peek < 0 || asteroids[i] > 0)
            {
                stack.Push(asteroids[i]);
                i++;
            }            
            else if (peek < -asteroids[i])
            {
                stack.Pop();
            }
            else if (peek == -asteroids[i])
            {
                stack.Pop();
                i++;
            }
            else if (peek > -asteroids[i])
            {
                i++;
            }
        }

        return stack.Reverse().ToArray();
    }
}