public class Solution
{
    public int PairSum(ListNode head)
    {
        var count = Enumerate(head).Count();
        var half = Enumerate(head).ElementAt(count / 2);
        var tail = Reverse(half);
        var result = Enumerate(head)
            .Take(count / 2)
            .Zip(Enumerate(tail))
            .Max(p => p.First.val + p.Second.val);

        Reverse(tail); // restore linked list
        return result;
    }

    public IEnumerable<ListNode> Enumerate(ListNode head)
    {
        while (head != null)
        {
            var next = head.next;
            yield return head;
            head = next;
        }
    }

    public ListNode Reverse(ListNode head)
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