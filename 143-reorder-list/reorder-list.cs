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