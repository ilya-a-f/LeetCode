public class MyStack
{
    private Queue<int> queue = new();
    
    public void Push(int x)
    {
        queue.Enqueue(x);

        for (var i = 1; i < queue.Count; i += 1)
        {
            var item = queue.Dequeue();
            queue.Enqueue(item);
        }
    }
    
    public int Pop() => queue.Dequeue();
    
    public int Top() => queue.Peek();
    
    public bool Empty() => queue.Count == 0;
}