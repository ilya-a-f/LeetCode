public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var list = new LinkedList<int>();
        list.AddLast(int.MinValue);

        var en = asteroids.GetEnumerator();
        var hasNext = en.MoveNext();

        while (hasNext)
        {
            var current = (int)en.Current;

            if (!(list.Last.Value > 0 && current < 0))
            {
                list.AddLast(current);
                hasNext = en.MoveNext();
                continue;
            }
            
            if (Math.Abs(list.Last.Value) < Math.Abs(current))
            {
                list.RemoveLast();
                continue;
            }

            if (Math.Abs(list.Last.Value) == Math.Abs(current))
            {
                list.RemoveLast();
                hasNext = en.MoveNext();
                continue;
            }

            if (Math.Abs(list.Last.Value) > Math.Abs(current))
            {
                hasNext = en.MoveNext();
                continue;
            }
        }

        return list.Skip(1).ToArray();
    }
}