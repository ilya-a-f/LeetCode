public class Solution
{
    public ListNode RemoveNodes(ListNode head)
    {
        ListNode prev = null;
        var max = int.MinValue;

        foreach (var node in head.Reverse().Enumerate())
        {
            //Console.WriteLine($"{node.val} >= {max} ? {node.val >= max}");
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

    public static ListNode Reverse(this ListNode head)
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