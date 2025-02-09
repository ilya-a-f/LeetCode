public class Solution
{
    public ListNode RemoveNodes(ListNode head)
    {
        LinkNodeExtensions.Reverse(ref head);
        ListNode prev = null;
        var max = int.MinValue;

        foreach (var node in head.Enumerate())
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
}

public static class LinkNodeExtensions
{
    public static IEnumerable<ListNode> Enumerate(this ListNode node)
    {
        while (node is not null)
        {
            var next = node.next;
            yield return node;
            node = next;
        }
    }

    public static ListNode Reverse(ref ListNode head)
    {
        ListNode prev = null;

        while (head is not null)
        {
            var next = head.next;
            head.next = prev;
            prev = head;
            head = next;
        }

        head = prev;
        return prev;
    }
}