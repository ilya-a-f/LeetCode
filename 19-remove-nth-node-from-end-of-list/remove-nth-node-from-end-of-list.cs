public class Solution
{
    public ListNode RemoveNthFromEnd(ListNode head, int n)
    {
        var nodes = Enumerate(head);
        var count = nodes.Count();
        ref var node = ref head;

        for (var i = 0; i < count - n; i++)
        {
            node = ref node.next;
        }

        node = node.next;
        return head;
    }

    public IEnumerable<ListNode> Enumerate(ListNode node)
    {
        while (node is not null)
        {
            yield return node;
            node = node.next;
        }
    }
}