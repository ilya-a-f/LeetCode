public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        var node = head;

        while (node.next != null)
        {
            var (a, b) = (node.val, node.next.val);

            while (b != 0)
                (a, b) = (b, a % b);

            node.next = new(a, node.next);
            node = node.next.next;
        }

        return head;
    }
}