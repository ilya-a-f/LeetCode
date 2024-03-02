public class Solution
{
    public ListNode InsertGreatestCommonDivisors(ListNode head)
    {
        foreach (var (node, next) in Enumerate(head))
        {
            if (next != null)
            {
                var gcd = GCD(node.val, next.val);
                node.next = new(gcd, next);
            }
        }
    
        return head;
    }

    public IEnumerable<(ListNode, ListNode)> Enumerate(ListNode node)
    {
        while (node is not null)
        {
            var next = node.next;
            yield return (node, next);
            node = next;
        }
    }

    public int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);
}