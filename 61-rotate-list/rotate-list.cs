public class Solution
{
    public ListNode RotateRight(ListNode head, int k)
    {
        if (head is null || k == 0)
        {
            return head;
        }

        var nodes = Enumerate(head);
        var count = nodes.Count();
        var split = count - k % count;
        var headNodes = nodes.Take(split);
        var tailNodes = nodes.Skip(split);
        var result = tailNodes.Concat(headNodes).ToList();

        var previous = null as ListNode;
        foreach (var current in result)
        {
            if (current != result.First())
            {
                previous.next = current;
            }

            if (current == result.Last())
            {
                current.next = null;
            }

            previous = current;
        }

        return result.First();
    }

    public IEnumerable<ListNode> Enumerate(ListNode head)
    {
        while (head is not null)
        {
            yield return head;
            head = head.next;
        }
    }       
}