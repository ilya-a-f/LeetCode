public class Solution
{
    public ListNode RemoveNthFromEnd(ListNode head, int n)
    {
        ref var node1 = ref head;
        ref var node2 = ref head;

        while (node1 is not null)
        {
            node1 = ref node1.next;
            node2 = ref node2.next;

            if ((n -= 1) == 0)
            {
                node2 = ref head;
            }
        }

        node2 = node2.next;
        return head;
    }
}