public class Solution
{
    public ListNode Partition(ListNode head, int x)
    {
        var headLT = null as ListNode;
        var headGE = null as ListNode;
        ref var tailLT = ref headLT;
        ref var tailGE = ref headGE;

        for (var node = head; node != null; node = node.next)
        {
            if (node.val < x)
            {
                tailLT = node;
                tailLT = ref node.next;
            }
            else
            {
                tailGE = node;
                tailGE = ref node.next;
            }
        }

        tailLT = headGE;
        tailGE = null;

        return headLT;
    }
}