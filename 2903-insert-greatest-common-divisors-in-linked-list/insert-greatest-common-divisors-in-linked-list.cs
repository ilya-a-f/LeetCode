public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        foreach (var node in Enumerate(head))
        {
            if (node.next != null)
            {
                var val = gcd(node.val, node.next.val);
                node.next = new(val, node.next);
            }
        }

        return head;

        IEnumerable<ListNode> Enumerate(ListNode node)
        {
            while (node != null)
            {
                var next = node.next;
                yield return node;
                node = next;
            }
        }

        int gcd(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return a;
        }
    }
}