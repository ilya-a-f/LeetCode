public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        var result = null as ListNode;
        var next = null as ListNode;

        for (var current = head; current != null; current = next)
        {
            next = current.next;
            current.next = result;
            result = current;
        }

        return result;
    }
}