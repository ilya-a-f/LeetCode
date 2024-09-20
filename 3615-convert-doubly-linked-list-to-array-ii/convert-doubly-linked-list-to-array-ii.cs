public class Solution
{
    public int[] ToArray(Node node)
    {
        var back = new List<int>();
        var front = new Stack<int>();

        for (var tail = node; tail != null; tail = tail.next)
            back.Add(tail.val);

        for (var head = node.prev; head != null; head = head.prev)
            front.Push(head.val);

        return [..front, ..back];
    }
}