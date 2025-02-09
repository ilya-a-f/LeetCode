public class Solution
{
    public ListNode RemoveNodes(ListNode head)
    {
        var max = int.MinValue;
        var nodes = Enumerate(head);
        var result = null as ListNode;

        foreach (var node in nodes.Reverse())
        {
            if (node.val >= max)
            {
                max = node.val;
                node.next = result;
                result = node;
            }
        }

        return result;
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

    public ListNode Reverse(ListNode head)
    {
        ListNode prev = null;

        foreach (var node in Enumerate(head))
        {
            node.next = prev;
            prev = node;
        }

        return prev;
    }
}