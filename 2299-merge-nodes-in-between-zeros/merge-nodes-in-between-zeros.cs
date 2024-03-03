public class Solution
{
    public ListNode MergeNodes(ListNode head)
    {
        var sum = 0;
        var result = null as ListNode;
        ref var last = ref result;

        foreach (var node in Enumerate(head).Skip(1))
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

        return result;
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