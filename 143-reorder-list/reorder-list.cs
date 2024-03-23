public class Solution
{
    public void ReorderList(ListNode head)
    {
        var list = new LinkedList<ListNode>();

        while (head != null)
        {
            list.AddLast(head);
            head = head.next;
        }

        ref var tail = ref head;
        var first = true;

        while (list.Any())
        {
            var node = first ? list.First : list.Last;
            tail = node.Value;
            tail = ref tail.next;
            list.Remove(node);
            first = !first;
        }

        tail = null;
    }
}