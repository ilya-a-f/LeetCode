public class Solution
{
    public ListNode RemoveElements(ListNode head, int val)
    {
        ref ListNode result = ref head;
        ref ListNode node = ref head;

        while (node != null)
        {
            if (node.val == val)
            {
                node = node.next;
            }
            else
            {
                node = ref node.next;
            }
        }

        return result;
    }
}