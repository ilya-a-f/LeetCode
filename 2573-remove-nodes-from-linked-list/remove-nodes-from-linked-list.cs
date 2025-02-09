public class Solution
{
    public ListNode RemoveNodes(ListNode head)
    {
        head = Reverse(head);
        ListNode prev = null;
        var max = int.MinValue;

        foreach (var node in Enumerate(head))
        {
            if (node.val >= max)
            {
                max = node.val;
                node.next = prev;
                prev = node;
            }
        }

        return prev;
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

    public ListNode Reverse(ListNode node)
    {
        ListNode prev = null;

        while (node is not null)
        {
            var next = node.next;
            node.next = prev;
            prev = node;
            node = next;
        }

        return prev;
    }
}