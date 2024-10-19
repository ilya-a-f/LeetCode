public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var tail = ref head;
        var prevVal = int.MinValue;

        for (var curr = head; curr != null; curr = curr.next)
        {
            if (curr.val != prevVal && curr.val != curr.next?.val)
            {
                tail = curr;
                tail = ref curr.next;
            }

            prevVal = curr.val;
        }

        tail = null;
        return head;
    }
}