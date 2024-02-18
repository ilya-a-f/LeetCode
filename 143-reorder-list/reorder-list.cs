public class Solution
{
    public void ReorderList(ListNode head)
    {
        var nodes = Enumerate(head);
        var count = nodes.Count();
        var half = (count + 1) / 2;
        var result = new ListNode[count];

        var enum1 = nodes.Take(half).GetEnumerator();
        var enum2 = nodes.Skip(half).Reverse().GetEnumerator();
        ref var prev = ref head;

        for (var i = 0; i < count; i++)
        {
            var curr = null as ListNode;
            if (i % 2 == 0)
            {
                enum1.MoveNext();
                curr = enum1.Current;

            }
            else
            {
                enum2.MoveNext();
                curr = enum2.Current;
            }
            
            prev = result[i] = curr;
            prev = ref curr.next;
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
}