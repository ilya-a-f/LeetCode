public class Solution
{
    record struct Char(char Chr, int Count)
    {
        public int Priority => -Chr;
    }

    public string RepeatLimitedString(string s, int repeatLimit)
    {
        var queue = new PriorityQueue<Char, int>();
        var chars = s.GroupBy(c => c, (c, gr) => new Char(c, gr.Count()));
        var result = new StringBuilder();
        var repeat = 0;

        foreach (var c in chars)
            queue.Enqueue(c, c.Priority);

        while (queue.TryDequeue(out var c, out _))
        {
            repeat = result is [.., var last] && last == c.Chr ? repeat + 1 : 1;
            
            if (repeat > repeatLimit)
            {
                if (!queue.TryDequeue(out var d, out _))
                    break;

                queue.Enqueue(c, c.Priority);
                c = d;
            }            

            result.Append(c.Chr);
            
            if (--c.Count != 0)
                queue.Enqueue(c, c.Priority);
        }
        
        return result.ToString();
    }
}