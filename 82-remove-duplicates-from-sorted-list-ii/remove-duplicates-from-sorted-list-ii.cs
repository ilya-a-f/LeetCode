public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var curr = ref head;

        var dupVal = -200;
        for (var node = head; node != null; node = node.next)
        {
            if (node.val == dupVal || node.next != null && node.val == node.next.val)
            {
                dupVal = node.val;
            }
            else
            {
                curr = node;
                curr = ref node.next;
            }
        }
        
        curr = null;
        return head;

    }
}