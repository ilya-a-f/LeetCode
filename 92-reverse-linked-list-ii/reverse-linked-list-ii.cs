public class Solution
{
    public ListNode ReverseBetween(ListNode head, int left, int right)
    {
        var index = 1;
        ref var tailL = ref head;

        while (index < left)
        {
            index += 1;
            tailL = ref tailL.next;
        }

        var curr = tailL;
        var prev = null as ListNode;
        ref var tailR = ref tailL.next;

        while (index <= right)
        {          
            index += 1;
            var next = curr.next;
            curr.next = prev;
            prev = curr;
            curr = next;
        }

        Console.WriteLine("tail1="+tailL.val);
        Console.WriteLine("tail2="+tailR?.val);
        Console.WriteLine("prev="+prev?.val);
        Console.WriteLine("curr="+curr?.val);
        tailL = prev;
        tailR = curr;

        var hh = head;
        while (hh is not null)
        {
            Console.Write(hh.val + " ");
            hh = hh.next;
        }

        return head;
    }
}