public class Solution
{
    public ListNode RotateRight(ListNode head, int k)
    {
        if (head is null || head.next is null || k == 0)
        {
            return head;
        }

        var nodes = Enumerate(head);
        var count = nodes.Count();
        var split = count - k % count;
        var headNodes = nodes.Take(split);
        var tailNodes = nodes.Skip(split);
        
        var previous = null as ListNode;
        var result = tailNodes.Concat(headNodes).ToList();

        foreach (var current in result)
        {
            if (previous is not null)
            {
                previous.next = current;
            }

            current.next = null;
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