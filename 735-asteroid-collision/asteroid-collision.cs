public class Solution
{
    public int[] AsteroidCollision(int[] asteroids)
    {
        var list = new Stack<int>();
        var en = asteroids.GetEnumerator();
        var hasNext = en.MoveNext();

        while (hasNext)
        {
            var current = (int)en.Current;

            if (list.Count == 0 || list.Peek() < 0 || current > 0)
            {
                list.Push(current);
                hasNext = en.MoveNext();
            }            
            else if (Math.Abs(list.Peek()) < Math.Abs(current))
            {
                list.Pop();
            }
            else if (Math.Abs(list.Peek()) == Math.Abs(current))
            {
                list.Pop();
                hasNext = en.MoveNext();
            }
            else if (Math.Abs(list.Peek()) > Math.Abs(current))
            {
                hasNext = en.MoveNext();
            }
        }

        return list.Reverse().ToArray();
    }
}