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
        while (TryAppend())
        {
            //Console.WriteLine("cycle " + result);
        };
        return result.ToString();

        bool TryAppend()
        {
            //Console.WriteLine($"enter tryappend {string.Join(",", queue.UnorderedItems)}");
            if (!queue.TryDequeue(out var chr, out var count) || count == 0)
                return false;

            //Console.WriteLine($"here 1. res={result} chr={chr}");

            if (result.Length < 2 || chr != result[^1] || chr != result[^2] || TryAppend())
            {
                //Console.WriteLine($"here 2. res={result}");
                result.Append(chr);
                queue.Enqueue(chr, --count);
                return true;
            }

            //Console.WriteLine("here 3");
            return false;
        }
    }
}