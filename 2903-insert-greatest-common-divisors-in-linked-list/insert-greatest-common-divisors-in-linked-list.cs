public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        var node = head;

        while (node.next is var next && next != null)
        {
            var (a, b) = (node.val, next.val);

            while (b != 0)
                (a, b) = (b, a % b);

            node.next = new(a, next);
            node = next;
        }

        return head;
    }
}