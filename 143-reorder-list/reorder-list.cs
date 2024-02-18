public class Solution
{
    public void ReorderList(ListNode head)
    {
        var nodes = Enumerate(head);
        var count = nodes.Count();
        var first = nodes.Take(count / 2);
        var second = nodes.Skip(count / 2).Reverse();
        ref var prev = ref head;

        foreach (var node in Alternate(first, second))
        {
            prev = node;
            prev = ref prev.next;
        }

        prev = null;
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

    public IEnumerable<ListNode> Alternate(
        IEnumerable<ListNode> first,
        IEnumerable<ListNode> second)
    {
        var enum1 = first.GetEnumerator();
        var enum2 = second.GetEnumerator();

        var hasNext1 = enum1.MoveNext();
        var hasNext2 = enum2.MoveNext();
        
        while (hasNext1 || hasNext2)
        {
            if (hasNext1)
            {
                yield return enum1.Current;
                hasNext1 = enum1.MoveNext();
            }

            if (hasNext2)
            {
                yield return enum2.Current;
                hasNext2 = enum2.MoveNext();
            }
        }
    }
}