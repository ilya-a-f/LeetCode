public class Solution
{
    public ListNode[] SplitCircularLinkedList(ListNode list)
    {
        var count = 1;
        var fast = list;
        var slow = list;

        while (fast.next != list)
        {
            count += 1;
            fast = fast.next;

            if (int.IsOddInteger(count))
                slow = slow.next;
        }

        var head1 = list;
        var head2 = slow.next;
        slow.next = head1;
        fast.next = head2;

        return [head1, head2];
    }
}