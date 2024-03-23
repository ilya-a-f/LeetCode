public class Solution
{
    public void ReorderList(ListNode head)
    {
        var list = new LinkedList<ListNode>();

        foreach (var node in Enumerate(head))
            list.AddLast(node);

        ref var tail = ref head;
        var fromHead = true;

        while (list.Any())
        {
            if (fromHead)
            {
                tail = list.First.Value;
                tail = ref list.First.Value.next;
                list.RemoveFirst();
                fromHead = false;
            }
            else
            {
                tail = list.Last.Value;
                tail = ref list.Last.Value.next;
                list.RemoveLast();
                fromHead = true;
            }
        }

        tail = null;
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