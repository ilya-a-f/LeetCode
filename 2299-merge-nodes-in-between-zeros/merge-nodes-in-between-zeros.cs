public class Solution
{
    public ListNode MergeNodes(ListNode head)
    {
        var sum = 0;
        var result = null as ListNode;
        ref var last = ref result;

        for (var node = head.next; node != null; node = node.next)
        {
            if (node.val == 0)
            {
                last = new(sum);
                last = ref last.next;
                sum = 0;
            }
            else
            {
                sum += node.val;
            }
        }

        return result;
    }
}