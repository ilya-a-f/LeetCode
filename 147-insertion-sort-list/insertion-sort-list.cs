public class Solution
{
    public ListNode InsertionSortList(ListNode head)
    {
        var output = null as ListNode;

        foreach (var input in Enumerate(head))
        {
            ref var node = ref FindInsertion(ref output, input);

            // insert
            input.next = node;
            node = input;
        }

        return output;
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

    public ref ListNode FindInsertion(ref ListNode output, ListNode input)
    {
        ref var node = ref output;

        while (node != null && node.val < input.val)
        {
            node = ref node.next;
        }

        return ref node;
    }
}