public class Solution
{
    public ListNode Partition(ListNode head, int x)
    {
        var headLT = null as ListNode;
        var headGE = null as ListNode;
        ref var tailLT = ref headLT;
        ref var tailGE = ref headGE;

        foreach (var node in Enumerate(head))
        {
            if (node.val < x)
            {
                tailLT = node;
                tailLT = ref node.next;
            }
            else
            {
                tailGE = node;
                tailGE = ref node.next;
            }
        }

        tailLT = headGE;
        tailGE = null;

        return headLT;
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