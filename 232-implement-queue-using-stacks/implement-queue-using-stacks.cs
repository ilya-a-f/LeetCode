public class MyQueue
{
    Stack<int> stackPop = new();
    Stack<int> stackPush = new();

    public MyQueue() { }
    
    public void Push(int x)
    {
        stackPush.Push(x);
    }
    
    public int Pop()
    {
        if (stackPop.Count == 0)
            CopyValues();

        return stackPop.Pop();
    }
    
    public int Peek()
    {
        if (stackPop.Count == 0)
            CopyValues();

        return stackPop.Peek();        
    }
    
    public bool Empty()
    {
        return stackPop.Count == 0 && stackPush.Count == 0;
    }

    private void CopyValues()
    {
        while (stackPush.Any())
            stackPop.Push(stackPush.Pop());
    }
}