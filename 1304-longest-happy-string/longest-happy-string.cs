public class Solution
{
    public string LongestDiverseString(int a, int b, int c)
    {
        var comparer = Comparer<int>.Create((a, b) => b - a);
        var queue = new PriorityQueue<char, int>(comparer);
        queue.Enqueue('a', a);
        queue.Enqueue('b', b);
        queue.Enqueue('c', c);

        var result = new StringBuilder();
        while (TryAppendNext());
        return result.ToString();

        bool TryAppendNext()
        {
            if (!queue.TryDequeue(out var chr, out var count) || count == 0)
                return false;

            if (result is not [.., var x, var y] ||
                chr != x || chr != y || TryAppendNext())
            {
                result.Append(chr);
                queue.Enqueue(chr, --count);
                return true;
            }

            return false;
        }
    }
}