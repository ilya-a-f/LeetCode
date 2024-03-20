public class Solution
{
    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        ref var start = ref list1;
        for (var i = 0; i < a - 1; i++)
            start = ref start.next;

        ref var end = ref list1;
        for (var i = 0; i < b + 1; i++)
            end = ref end.next;

        ref var node = ref list2;
        while (node != null)
           node = ref node.next;

        start.next = list2;
        node = end;

        return list1;    
    }
}