public class Solution
{
    public ListNode[] SplitCircularLinkedList(ListNode list)
    {
        var count = 0;

        foreach (var node in Enumerate(list))
        {
            count++;

            if (node.next == list)
                break;
        }
        
        var half = (count + 1) / 2;
        var tail = Enumerate(list).ElementAt(half - 1);
        var last = Enumerate(list).ElementAt(count - 1);
        var head2 = tail.next;
        tail.next = list;
        last.next = head2;

        return [list, head2];

        IEnumerable<ListNode> Enumerate(ListNode head)
        {
            for (var node = head; node != null; node = node.next)
                yield return node;
        }        
    }
}