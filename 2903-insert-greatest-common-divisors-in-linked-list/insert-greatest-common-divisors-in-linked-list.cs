public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        var node = head;

        while (node.next != null)
        {
            var val = gcd(node.val, node.next.val);

            var next = node.next;
            node.next = new(val, node.next);
            node = next;
        }

        return head;

        int gcd(int a, int b) => b == 0 ? a : gcd(b, a % b);
    }
}