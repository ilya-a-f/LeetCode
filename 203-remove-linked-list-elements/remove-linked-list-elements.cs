public class Solution
{
    public ListNode RemoveElements(ListNode head, int val)
    {
        ref ListNode result = ref head;
        ref ListNode current = ref head;

        while (current != null)
        {
            if (current.val == val)
            {
                current = current.next;
            }
            else
            {
                current = ref current.next;
            }
        }

        return result;
    }
}