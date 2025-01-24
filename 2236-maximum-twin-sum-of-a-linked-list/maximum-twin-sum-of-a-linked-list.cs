public class Solution
{
    public int PairSum(ListNode head)
    {
        var count = head.Nodes().Count();
        var middle = head.Nodes().ElementAt(count / 2);
        var twins = middle.ReverseList();
        var result = head.Nodes().Zip(twins.Nodes())
            .Max(p => p.First.val + p.Second.val);

        // restore input
        middle.ReverseList();
        return result;
    }
}

public static class ListNodeExtensions
{
    public static IEnumerable<ListNode> Nodes(this ListNode head)
    {
        for (var node = head; node != null; node = node.next)
        {
            yield return node;
        }
    }

    public static ListNode ReverseList(this ListNode head)
    {
        ListNode node = head, prev = null;

        while (node != null)
        {
            var next = node.next;
            node.next = prev;
            prev = node;
            node = next;
        }

        return prev;
    }
}