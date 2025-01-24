public class Solution
{
    public int PairSum(ListNode head)
    {
        var n = Enumerate(head).Count();
        var mid = Enumerate(head).ElementAt(n / 2);
        var tail = ReverseList(mid);
        var result = Enumerate(head).Zip(Enumerate(tail))
            .Max(p => p.First.val + p.Second.val);

        // restore linked list
        //ReverseList(tail);
        return result;
    }

    private IEnumerable<ListNode> Enumerate(ListNode head)
    {
        for (var node = head; node != null; node = node.next)
        {
            yield return node;
        }
    }

    private ListNode ReverseList(ListNode head)
    {
        ListNode node = head, prev = null;

        while (node != null)
        {
            var next = node.next;
            node.next = prev;
            prev = node;
            node = next;
        }

        return prev;
    }
}