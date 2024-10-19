public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var curr = ref head;

        while (curr is not null)
        {
            var next = curr.next;

            while (curr.val == next?.val)
                next = next.next;

            if (curr.next == next)
                curr = ref curr.next;
            else
                curr = next;
        }

        return head;
    }
}