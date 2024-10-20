public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        int? prevVal = null;
        ref var tail = ref head;

        for (var curr = head; curr != null; curr = curr.next)
        {
            if (curr.val != curr.next?.val &&
                curr.val != prevVal)
            {
                tail = curr;
                tail = ref tail.next;
            }

            prevVal = curr.val;
        }

        tail = null;
        return head;
    }
}