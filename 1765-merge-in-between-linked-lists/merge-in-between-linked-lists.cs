public class Solution
{
    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        ref var head1 = ref GetNode(ref list1, a);
        ref var tail1 = ref GetNode(ref list1, b + 1);
        ref var tail2 = ref GetTail(ref list2);

        head1 = list2;
        tail2 = tail1;
        return list1;
    }

    public ref ListNode GetNode(ref ListNode head, int n)
    {
        ref var node = ref head;

        for (var i = 0; i < n; i++)
            node = ref node.next;

        return ref node;
    }

    public ref ListNode GetTail(ref ListNode head)
    {
        ref var node = ref head;

        while (node != null)
           node = ref node.next;

        return ref node;
    }
}