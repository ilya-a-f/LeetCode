public class Solution
{
    public ListNode MergeNodes(ListNode head)
    {
        var result = null as ListNode;
        ref var last = ref result;
        var node = head.next;
        var sum = 0;

        while (node != null)
        {
            if (node.val == 0)
            {
                last = new(sum);
                last = ref last.next;
                sum = 0;
            }

            sum += node.val;
            node = node.next;
        }

        return result;
    }
}