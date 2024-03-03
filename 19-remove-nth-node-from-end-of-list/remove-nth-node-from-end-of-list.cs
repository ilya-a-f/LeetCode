public class Solution
{
    public ListNode RemoveNthFromEnd(ListNode head, int n)
    {
        ref var fast = ref head;
        ref var slow = ref head;

        while (fast != null)
        {
            fast = ref fast.next;
            slow = ref slow.next;

            if ((n -= 1) == 0)
            {
                slow = ref head;
            }
        }

        slow = slow.next;
        return head;
    }
}