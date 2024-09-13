public class Solution
{
    public ListNode[] SplitCircularLinkedList(ListNode list)
    {
        var index = 0;
        var slow = list;
        var fast = list;

        while (fast.next != list)
        {
            if (int.IsEvenInteger(++index))
                slow = slow.next;

            fast = fast.next;
        }

        //Console.WriteLine(slow.val + " " + fast.val);

        
        var head1 = list;
        var head2 = slow.next;
        slow.next = head1;
        fast.next = head2;

        return [head1, head2];
    }
}