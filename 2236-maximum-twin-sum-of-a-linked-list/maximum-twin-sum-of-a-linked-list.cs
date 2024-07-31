public class Solution
{
    public int PairSum(ListNode head)
    {
        var half = Enumerate(head).Count() / 2;
        var last = Reverse(Enumerate(head).ElementAt(half));
        var result = Enumerate(last).Zip(Enumerate(head), (a, b) => a.val + b.val).Max();
        var last2 = Reverse(last);
        System.Diagnostics.Debug.Assert(last == last2);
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