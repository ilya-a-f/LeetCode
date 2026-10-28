public class CustomStack
{
    List<(int Val, int Inc)> stack;
    int maxSize;

    public CustomStack(int maxSize)
    {
        this.maxSize = maxSize;
        stack = new(maxSize);
    }
    
    public void Push(int x)
    {
        if (stack.Count < maxSize)
            stack.Add((x, 0));

        //Console.WriteLine($"Push {x} - {string.Join(",", stack)}");
    }
    
    public int Pop()
    {
        if (stack.Count == 0)
            return -1;

        var pop = stack[^1];
        stack.RemoveAt(stack.Count - 1);

        if (stack.Count > 0)
            stack[^1] = stack[^1] with { Inc = stack[^1].Inc + pop.Inc };

        //Console.WriteLine($"Pop - {string.Join(",", stack)}");
        
        return pop.Val + pop.Inc;
    }

    public void Increment(int k, int val)
    {
        var i = Math.Min(k, stack.Count);
        if (i == 0)
            return;

        var item = stack[i - 1];
        stack[i - 1] = item with { Inc = item.Inc + val };

        //Console.WriteLine($"Inc {k} {val} - {string.Join(",", stack)}");
    }
}