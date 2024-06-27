public class MinStack
{
    List<(int Val, int Min)> stack = new();

    public void Push(int val)
    {
        var min = stack.Count > 0 &&
            stack[^1].Min < val ?
            stack[^1].Min : val;

        stack.Add((val, min));
    }

    public int GetMin() => stack[^1].Min;

    public int Top() => stack[^1].Val;

    public void Pop() => stack.RemoveAt(stack.Count - 1);
}