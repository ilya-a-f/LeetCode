public class Solution
{
    public ListNode SwapNodes(ListNode head, int k)
    {
        ref var node1 = ref head;
        ref var node2 = ref head;

        // search
        for (ref var curr = ref head; curr != null; curr = ref curr.next)
        {
            node2 = ref node2.next;

            if ((k -= 1) == 0)
            {
                node1 = ref curr;
                node2 = ref head;
            }
        }

        // swap
        (node1, node2) = (node2, node1);
        (node1.next, node2.next) = (node2.next, node1.next);

        return head;
    }
}