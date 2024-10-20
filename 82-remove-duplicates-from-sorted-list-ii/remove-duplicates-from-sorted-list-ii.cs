public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ListNode prev = null;
        ref var tail = ref head;

        foreach (var curr in Nodes(head))
        {
            if (IsDistinct(prev, curr))
            {
                tail = curr;
                tail = ref tail.next;
            }

            prev = curr;
        }

        tail = null;
        return head;

        bool IsDistinct(ListNode prev, ListNode curr) =>
            curr.val != prev?.val && curr.val != curr.next?.val;

        IEnumerable<ListNode> Nodes(ListNode head)
        {
            for (var node = head; node != null; node = node.next)
                yield return node;
        }
    }
}