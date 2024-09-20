public class Solution
{
    public int[] ToArray(Node node)
    {
        var front = new Stack<int>();
        var back = new List<int>();

        for (var head = node; head != null; head = head.prev)
            front.Push(head.val);

        for (var tail = node.next; tail != null; tail = tail.next)
            back.Add(tail.val);

        return [..front, ..back];
    }
}