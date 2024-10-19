public class Solution
{
    public ListNode DeleteDuplicates(ListNode head)
    {
        ref var tail = ref head;

        foreach (var (prev, curr) in Enumerate(head))
        {
            if (curr.val != prev?.val && curr.val != curr.next?.val)
            {
                tail = curr;
                tail = ref curr.next;
            }
        }

        tail = null;
        return head;

        IEnumerable<(ListNode prev, ListNode curr)> Enumerate(ListNode head)
        {
            ListNode prev = null, curr = head;

            while (curr != null)
            {
                yield return (prev, curr);
                prev = curr;
                curr = curr.next;
            }
        }
    }
}