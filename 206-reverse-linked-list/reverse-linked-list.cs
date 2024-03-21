public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        return Enumerate(head).Aggregate(null as ListNode, (last, node) =>
        {
            node.next = last;
            return last = node;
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