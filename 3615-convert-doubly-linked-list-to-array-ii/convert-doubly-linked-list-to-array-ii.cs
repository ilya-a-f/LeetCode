public class Solution
{
    public int[] ToArray(Node node)
    {
        var left = new Stack<int>();
        var right = new List<int>();

        for (var prev = node.prev; prev != null; prev = prev.prev)
            left.Push(prev.val);

        for (var next = node.next; next != null; next = next.next)
            right.Add(next.val);

        return [..left, node.val, ..right];
    }
}