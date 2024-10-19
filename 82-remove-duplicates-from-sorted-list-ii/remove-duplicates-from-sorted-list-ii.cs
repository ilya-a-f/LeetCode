using ListNodes = (ListNode prev, ListNode curr);

public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var tail = ref head;

        foreach (var nodes in Nodes(head).Where(IsDistinct))
        {
            tail = nodes.curr;
            tail = ref tail.next;
        }

        tail = null;
        return head;

        bool IsDistinct(ListNodes nodes) =>
            nodes.curr.val != nodes.prev?.val &&
            nodes.curr.val != nodes.curr.next?.val;

        IEnumerable<ListNodes> Nodes(ListNode head)
        {
            ListNode prev = null;

            for (var curr = head; curr != null; curr = curr.next)
            {
                yield return (prev, curr);
                prev = curr;
            }
        }
    }
}