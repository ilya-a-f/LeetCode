public class Solution
{
    public string ReorganizeString(string s)
    {
        var freq = s.GroupBy(c => c, (key, gr) => (key, gr.Count()));
        var comp = Comparer<int>.Create((a, b) => b.CompareTo(a));
        var queue = new PriorityQueue<char, int>(freq, comp);

        var result = new StringBuilder();
        while (TryAppendNext());
        return result.Length == s.Length ? result.ToString() : string.Empty;

        bool TryAppendNext()
        {
            if (!queue.TryDequeue(out var letter, out var count) || count == 0)
                return false;

            if (result.Length > 0 && result[^1] == letter && !TryAppendNext())
                return false;

            queue.Enqueue(letter, --count);
            result.Append(letter);
            return true;
        }
    }
}