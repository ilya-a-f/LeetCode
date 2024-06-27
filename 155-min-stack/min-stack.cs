public class MinStack
{
    Stack<int> mins = new();
    Stack<int> vals = new();

    public void Push(int val)
    {
        var min = mins.TryPeek(out var peek) &&
            peek < val ? peek : val;

        mins.Push(min);
        vals.Push(val);
    }

    public void Pop()
    {
        vals.Pop();
        mins.Pop();
    }

    public int Top() => vals.Peek();

    public int GetMin() => mins.Peek();
}