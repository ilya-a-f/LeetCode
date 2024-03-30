public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var list = new LinkedList<int>();
        var en = asteroids.GetEnumerator();
        var hasNext = en.MoveNext();

        while (hasNext)
        {
            var current = (int)en.Current;
            //var lst = string.Join(", ", list);
            //Console.WriteLine($"list={lst}, cur={current}");

            if (list.Count == 0 ||
                list.Last.Value < 0 && current < 0 ||
                list.Last.Value < 0 && current > 0 ||
                list.Last.Value > 0 && current > 0)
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

        return list.ToArray();
    }
}