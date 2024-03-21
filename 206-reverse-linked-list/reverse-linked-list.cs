public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        var prev = null as ListNode;

        foreach (var node in Enumerate(head))
        {
            node.next = prev;
            prev = node;
        }     

        return prev;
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