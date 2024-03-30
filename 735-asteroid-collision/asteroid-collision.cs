public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var i = 0;
        var list = new List<int>();

        while (i < asteroids.Length)
        {
            if (list.Count == 0 || list[^1] < 0 || asteroids[i] > 0)
            {
                // no collision
                list.Add(asteroids[i]);
                i += 1;
            }
            else // collision
            {
                var last = list[^1];

                if (last <= -asteroids[i])
                {
                    list.RemoveAt(list.Count - 1);
                }
            
                if (last >= -asteroids[i])
                {
                    i += 1;
                }
            }
        }

        return list.ToArray();
    }
}