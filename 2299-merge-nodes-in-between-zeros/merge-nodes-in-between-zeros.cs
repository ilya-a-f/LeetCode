public class Solution
{
    public ListNode MergeNodes(ListNode head)
    {
        var result = null as ListNode;
        ref var last = ref result;
        var sum = 0;

        foreach (var node in Enumerate(head))
        {
            if (node.val != 0)
            {
                sum += node.val;
            }
            else
            {
                last = new(sum);
                last = ref last.next;
                sum = 0;
            }
        }

        return result.next;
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