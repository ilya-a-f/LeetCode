public class Solution
{
    public ListNode InsertionSortList(ListNode head)
    {
        var nodes = Enumerate(head);
        var result = null as ListNode;

        foreach (var node in nodes)
        {
            ref var insert = ref FindInsertion(ref result, node.val);
            node.next = insert;
            insert = node;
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

    public ref ListNode FindInsertion(ref ListNode head, int val)
    {
        ref var node = ref head;

        while (node != null && node.val < val)
        {
            node = ref node.next;
        }

        return ref node;
    }
}