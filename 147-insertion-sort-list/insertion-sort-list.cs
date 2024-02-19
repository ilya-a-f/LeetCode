public class Solution
{
    public ListNode InsertionSortList(ListNode head)
    {
        var nodes = Enumerate(head);
        var result = null as ListNode;

        foreach (var node in nodes)
        {
            ref var current = ref result;

            while (current != null && node.val > current.val)
            {
                current = ref current.next;
            }

            var tmp = current;
            current = node;
            current = ref node.next;
            current = tmp;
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
}