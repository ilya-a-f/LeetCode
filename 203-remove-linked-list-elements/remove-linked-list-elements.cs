public class Solution
{
    public ListNode RemoveElements(ListNode head, int val)
    {
        ref var node = ref head;

        while (node != null)
        {
            if (val == node.val)
                node = node.next;
            else
                node = ref node.next;
        }

        return head;
    }
}