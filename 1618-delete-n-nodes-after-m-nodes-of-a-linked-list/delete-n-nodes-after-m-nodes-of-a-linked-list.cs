public class Solution
{
    public ListNode DeleteNodes(ListNode head, int m, int n)
    {
        ref var current = ref head;

        while (current != null)
        {
            for (var i = 0; i < m && current != null; i++)
                current = ref current.next;

            for (var j = 0; j < n && current != null; j++)
                current = current.next;
        }

        return head;
    }
}