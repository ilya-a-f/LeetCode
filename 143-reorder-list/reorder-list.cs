public class Solution
{
    public void ReorderList(ListNode head)
    {
        var list = new LinkedList<ListNode>();

        for (var node = head; node != null; node = node.next)
        {
            list.AddLast(node);
        }

        ref var tail = ref head;

        for (int i = 0, n = list.Count; i < n; i++)
        {
            var node = i % 2 == 0 ? list.First : list.Last;
            tail = node.Value;
            tail = ref tail.next;
            list.Remove(node);
        }

        tail = null;
    }
}