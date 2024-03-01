public class Solution
{
    public ListNode DoubleIt(ListNode head)
    {
        var node = new ListNode(0, head);
        var prev = node;

        while (head != null)
        {
            prev.val += head.val * 2 / 10;
            head.val  = head.val * 2 % 10;
            prev = head;
            head = head.next;
        }

        return node.val == 0 ? node.next : node;
    }
}