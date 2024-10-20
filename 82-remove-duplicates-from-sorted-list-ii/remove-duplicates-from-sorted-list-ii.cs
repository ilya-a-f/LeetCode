public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var tail = ref head;
        var prev = null as ListNode;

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

        static bool IsDistinct(ListNode prev, ListNode curr) =>
            curr.val != prev?.val && curr.val != curr.next?.val;

        static IEnumerable<ListNode> Nodes(ListNode head)
        {
            for (var node = head; node != null; node = node.next)
                yield return node;
        }
    }
}