public class Solution
{
    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        ref var head1 = ref GetNodeN(ref list1, a);
        ref var tail1 = ref GetNodeN(ref list1, b + 1);

        ref var tail2 = ref list2;
        while (tail2 != null)
           tail2 = ref tail2.next;

        head1 = list2;
        tail2 = tail1;
        return list1;
    }

    public ref ListNode GetNodeN(ref ListNode head, int n)
    {
        ref var node = ref head;

        while ((n -= 1) >= 0)
            node = ref node.next;

        return ref node;
    }
}