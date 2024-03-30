public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var i = 0;
        var list = new List<int>();

        while (i < asteroids.Length)
        {
            var last = list.Count > 0 ? list[^1] : int.MinValue;
            var asteroid = asteroids[i];

            if  (last < 0 || asteroid > 0)
            {
                // no collision
                list.Add(asteroid);
                i += 1;
            }
            else // collision
            {
                if (last <= -asteroid)
                {
                    list.RemoveAt(list.Count - 1);
                }
            
                if (last >= -asteroid)
                {
                    i += 1;
                }
            }
        }

        return list.ToArray();
    }
}