public class Solution
{
    record struct ListNodes(ListNode prev, ListNode curr);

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

        static bool IsDistinct(ListNodes nodes) =>
            nodes.curr.val != nodes.prev?.val &&
            nodes.curr.val != nodes.curr.next?.val;

        static IEnumerable<ListNodes> Nodes(ListNode head)
        {
            ListNode prev = null;

            for (var curr = head; curr != null; curr = curr.next)
            {
                yield return new ListNodes(prev, curr);
                prev = curr;
            }
        }
    }
}