public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var list = new Stack<int>();
        var i = 0;

        while (i < asteroids.Length)
        {
            var current = asteroids[i];

            if (list.Count == 0 || list.Peek() < 0 || current > 0)
            {
                list.Push(current);
                i ++;
            }            
            else if (Math.Abs(list.Peek()) < Math.Abs(current))
            {
                list.Pop();
            }
            else if (Math.Abs(list.Peek()) == Math.Abs(current))
            {
                list.Pop();
                i++;
            }
            else if (Math.Abs(list.Peek()) > Math.Abs(current))
            {
                i++;
            }
        }

        return list.Reverse().ToArray();
    }
}