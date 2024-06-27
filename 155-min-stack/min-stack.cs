public class MinStack
{
    Stack<(int Val, int Min)> stack = new();

    public void Push(int val)
    {
        var min = stack.TryPeek(out var peek) &&
            peek.Min < val ? peek.Min : val;

        stack.Push((val, min));
    }

    public void Pop() => stack.Pop();

    public int Top() => stack.Peek().Val;

    public int GetMin() => stack.Peek().Min;
}