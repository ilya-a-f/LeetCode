public class Solution
{
    public ListNode AddTwoNumbers(ListNode l1, ListNode l2)
    {
        var rl1 = ReverseCopy(l1);
        var rl2 = ReverseCopy(l2);

        var val = 0;
        var res = null as ListNode;

        while (rl1 is not null || rl2 is not null)
        {
            val += rl1?.val ?? 0;
            val += rl2?.val ?? 0;

            res = new ListNode(val % 10, res);
            val /= 10;

            rl1 = rl1?.next;
            rl2 = rl2?.next;
        }

        if (val != 0)
        {
            res = new ListNode(val, res);
        }

        return res;
    }

    public ListNode ReverseCopy(ListNode node)
    {
        var head = null as ListNode;

        while (node is not null)
        {
            head = new ListNode(node.val, head);
            node = node.next;
        }

        return head;
    }
}