public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        var result = null as ListNode;
        var current = head;

        while (current != null)
        {
            var next = current.next;
            current.next = result;
            result = current;
            current = next;
        }

        return result;
    }
}