public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        var node = head;

        while (node.next != null)
        {
            var val = gcd(node.val, node.next.val);
            node.next = new(val, node.next);
            node = node.next.next;
        }

        return head;

        int gcd(int a, int b) => b == 0 ? a : gcd(b, a % b);
    }
}