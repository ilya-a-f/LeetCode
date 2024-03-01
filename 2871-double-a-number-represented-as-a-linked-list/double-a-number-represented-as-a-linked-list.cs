public class Solution
{
    public ListNode DoubleIt(ListNode head)
    {
        var result = new ListNode(0);
        var prev = result;

        while (head is not null)
        {
            prev.val += head.val * 2 / 10;
            prev.next = new ListNode(head.val * 2 % 10);
            prev = prev.next;
            head = head.next;
        }

        return result.val == 0 ? result.next : result;
    }
}