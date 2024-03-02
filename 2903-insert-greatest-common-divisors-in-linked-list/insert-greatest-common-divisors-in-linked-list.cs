public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        foreach (var node in Enumerate(head))
        {
            if (node.next != null)
            {
                var val = GCD(node.val, node.next.val);
                node.next = new(val, node.next);
            }
        }

        return head;
    }

    public IEnumerable<ListNode> Enumerate(ListNode node)
    {
        while (node is not null)
        {
            var next = node.next;
            yield return node;
            node = next;
        }
    }

    public int GCD(int a, int b)
    {
        return b == 0 ? a : GCD(b, a % b);
    }
}