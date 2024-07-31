public class Solution
{
    public int PairSum(ListNode head)
    {
        var n = Enumerate(head).Count();
        var mid = Enumerate(head).ElementAt(n / 2);
        var tail = Reverse(mid);
        var result = Enumerate(head)
            .Zip(Enumerate(tail))
            .Max(p => p.First.val + p.Second.val);

        Reverse(tail); // restore linked list
        return result;
    }

    private IEnumerable<ListNode> Enumerate(ListNode head)
    {
        while (head != null)
        {
            var next = head.next;
            yield return head;
            head = next;
        }
    }

    private ListNode Reverse(ListNode head)
    {
        var prev = null as ListNode;

        foreach (var node in Enumerate(head))
        {
            node.next = prev;
            prev = node;
        }

        return prev;
    }
}