public class Solution
{
    public ListNode SwapNodes(ListNode head, int k)
    {
        ref var node1 = ref head;
        ref var node2 = ref head;

        for (ref var curr = ref head; curr != null; curr = ref curr.next)
        {
            node2 = ref node2.next;

            if ((k -= 1) == 0)
            {
                node1 = ref curr;
                node2 = ref head;
            }
        }

        var tmp = node2.val;
        node2.val = node1.val;
        node1.val = tmp;

        return head;
    }
}