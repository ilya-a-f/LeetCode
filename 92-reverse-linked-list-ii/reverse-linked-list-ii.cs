public class Solution
{
    public ListNode ReverseBetween(ListNode head, int left, int right)
    {
        ref var node = ref head;

        // skip unchanged
        for (var i = 1; i < left; i++)
        {
            node = ref node.next;
        }

        // reverse
        var curr = node;
        var prev = null as ListNode;

        for (var i = left; i <= right; i++)
        {
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }

        // reconnect
        node.next = curr;
        node = prev;

        return head;
    }
}