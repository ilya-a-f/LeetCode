public class Solution
{
    public ListNode ReverseBetween(ListNode head, int left, int right)
    {
        ref var nodeL = ref head;

        // skip unchanged sublist
        for (var i = 1; i < left; i++)
        {
            nodeL = ref nodeL.next;
        }

        var curr = nodeL;
        var prev = null as ListNode;

        // reverse sublist
        for (var i = left; i <= right; i++)
        {
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }

        // reconnect sublists
        nodeL.next = curr;
        nodeL = prev;        
        return head;
    }
}