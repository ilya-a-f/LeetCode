public class Solution
{
    public int PairSum(ListNode head)
    {
        var prev = null as ListNode;
        var half = Enumerate(head).Count() / 2;
        var mid = Enumerate(head).ElementAt(half);

        foreach (var node in Enumerate(mid).Take(half))
        {
            node.next = prev;
            prev = node;
        }

        var result = Enumerate(prev).Zip(Enumerate(head), (a, b) => a.val + b.val).Max();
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
}