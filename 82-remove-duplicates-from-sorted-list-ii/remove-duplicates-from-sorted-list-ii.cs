public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var curr = ref head;

        while (curr is not null)
        {
            if (curr.val != curr.next?.val)
            {
                curr = ref curr.next;
            }
            else
            {
                var skip = curr.val;
                while (curr?.val == skip)
                    curr = curr.next;
            }
        }

        return head;
    }
}