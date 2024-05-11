public class MyQueue
{
    Stack<int> stackIn = new();

    Stack<int> stackOut = new();

    public MyQueue() { }

    public void Push(int x)
    {
        stackIn.Push(x);
    }

    public int Pop()
    {
        this.CheckStackOut();
        return stackOut.Pop();
    }

    public int Peek()
    {
        this.CheckStackOut();
        return stackOut.Peek();
    }

    public bool Empty()
    {
        return stackIn.Count == 0 &&
            stackOut.Count == 0;
    }

    private void CheckStackOut()
    {
        if (stackOut.Count == 0)
        {
            while (stackIn.Any())
            {
                var value = stackIn.Pop();
                stackOut.Push(value);
            }
        }
    }
}