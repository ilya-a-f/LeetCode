public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        return Enumerate(head).Aggregate(null as ListNode, (prev, curr) =>
        {
            curr.next = prev;
            return curr;
        });
    }

    public IEnumerable<ListNode> Enumerate(ListNode node)
    {
        while (node != null)
        {
            var next = node.next;
            yield return node;
            node = next;
        }
    }
}